# Phase 19A Q1 Condition 1 — SQLite provider compatibility evidence

**CONDITIONAL.** Persistent guards worked on the verified x64 application Debug binaries with a nonpooled connection and native flag registration. An unrevoked pooled capability leaked to a different borrower and allowed a write. Release identity and actual startup/restore registration remain unproved. Keep Q1-06 and Q1-07 open.

Scope covers [T2, T8 and T11](Phase19ATechnicalDesign.md) and [Q1 sections 3 and 8](Phase19AQ1SQLiteFinancialIntegrityReview.md). Baseline dev 8e0ea68934b640d1b0298a4a42127361bffd2096, five earlier untracked Phase 19A documents. No application launch, store database access or production edits. A separate .NET 10 console process used new GUID-named SQLite files in an isolated temporary directory on Windows.

## 1. Binary identities

[Kirana.App.csproj](../src/Kirana.App/Kirana.App.csproj) targets net10.0-windows10.0.19041.0, x64, win-x64, WindowsPackageType None. Input directory was `src/Kirana.App/bin/x64/Debug/net10.0-windows10.0.19041.0`. Kirana.App.deps.json resolves Microsoft.Data.Sqlite.Core and EF Core SQLite 10.0.10, SQLitePCLRaw bundle_e_sqlite3/config.e_sqlite3/core/provider.e_sqlite3 3.0.5 and SQLite 3.53.4.

Input and actual process module SHA-256 values matched. Managed assembly versions came from assembly metadata. Native version came from the opened connection.

| DLL | Version | SHA-256 |
|---|---|---|
| Microsoft.Data.Sqlite | 10.0.10.0 | 1078D41C6C0F2CEE48A8B706E3A54CE145705993F19F703D2B3BDF2ABCC59088 |
| SQLitePCLRaw.core | 3.0.5.3129 | B72C9DFE1479A568D6B84E249EAF949E76C757888F8056FB6DDB9C0480E0DD25 |
| SQLitePCLRaw.provider.e_sqlite3 | 3.0.5.3129 | 6D6CB90DE643C6B4B15F973D1E304F7DD91E8BF053C35013E4EA095D85B53655 |
| SQLitePCLRaw.batteries_v2 | 3.0.5.3129 | 1EE3C6FF4D39171690D6FF6F84B4D876ED038CA28E39BB6E74995F52D2AACF8B |
| e_sqlite3 | 3.53.4 | 6AD8E149F8CE3ED3716402B4B3A2268EBBDC7B64391B5FAFED747E03BB1B9418 |

sqlite_source_id() returned `2026-07-24 19:02:57 bf7c7f30031888f4e796e429ab3978879485813aaca6f641c7b33e4e09459bcc`.

## 2. Registration evidence

The high-level SqliteConnection.CreateFunction<int,int> with isDeterministic=false produced SQLite error 1, unsafe use of permit(), when the trigger fired. Reflection and execution verified the SQLitePCL.raw.sqlite3_create_function(sqlite3, string, int, int, object, delegate_function_scalar) overload via SqliteConnection.Handle. Registration returned SQLITE_OK (0). The fourth argument was 0x200000. pragma_function_list reported flags 2097152, exactly SQLITE_INNOCUOUS, with SQLITE_DETERMINISTIC (0x800) and SQLITE_DIRECTONLY (0x80000) clear. The numeric constant was used directly. No native shim was needed.

[SQLite function flags](https://sqlite.org/c3ref/c_deterministic.html) explain why schema invocation under restricted trust needs the innocuous flag. Passing the flag is a security assertion, not a safety certification. A stateful authorization oracle can disclose information through SQL. Review the real callback for indirect disclosure, side effects and untrusted schema before allowing this assertion.

## 3. Executed disposable results

The permanent BEFORE INSERT guard checked a numeric operation key and amount 500, using IS NOT 1 for null-safe denial and explicit PK and alternate-key collision checks. UPDATE and DELETE were always forbidden. Extended error 1811 means trigger constraint rejection.

| Case | Observed |
|---|---|
| Missing function | Error 1, no such function |
| Inactive, SQL NULL result, wrong key, wrong amount | Each 1811 guard |
| Key 7, amount 500 | Insert succeeded |
| UPDATE and DELETE while armed | Each 1811 immutable |
| INSERT OR REPLACE on unique key and on primary key while otherwise authorized | Each 1811 collision |
| Second simultaneously open connection while first armed for key 8 | Missing function error 1, then 1811 after inactive registration |
| Unprotected notes table with missing predicate | Insert succeeded |
| Revoke active key | 1811. Before pooling the sole row was (1,7,500) |

## 4. Security settings

Every Open in the final run immediately set and read back trusted_schema=0, recursive_triggers=1 and foreign_keys=1. All eleven checks returned 0,1,1. No guard test relaxed them. The fixture verifies FK enablement only. Cascades require a separate graph test.

## 5. Lifecycle, pool and restore

- A nonpooled raw-only connection closed armed, reopened without permit (error 1), then denied with a new inactive registration (1811). A separate mixed-registration control reopened with the earlier managed registration, giving unsafe use until raw registration replaced it. Do not mix the two APIs.
- **Unsafe pooled control.** The next logical connection received the same Handle object. Its insert (3,9,500) succeeded without its own registration. The final rows were (1,7,500) and (3,9,500). The extra row is the demonstrated failure. Rebinding inactive denied access.
- Repeating with explicit token revocation before Close reused the same handle and rejected the next borrower's key 10 with 1811. This one path does not prove exception-safe pooling.
- BackupDatabase copied only the synthetic database. After closing and reopening the copy, the persistent trigger failed closed without registration, denied inactive, allowed a notes insert, and accepted the intended protected write after activation.
- [Startup](../src/Kirana.App/App.xaml.cs#L110) migrates and seeds via [UseSqlite](../src/Kirana.Infrastructure/DependencyInjection.cs#L28). [Restore](../src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs#L202) opens its own connection and inserts AuditLogs. [Backup helper](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs#L290) disables pooling for these raw paths. No posting predicate registration was found in src. The simulated note insert cannot establish compatibility of a future guarded AuditLogs table. Actual startup and restore integration remain outstanding.

## 6. Packaging boundary

The native input runtimes/win-x64/native/e_sqlite3.dll also matches the cached SQLite/3.53.4 win-x64 asset. The inspected workspace yielded Debug output only, no distributable Kirana release or publish profile proving deployment. Windows App SDK support packages in obj are insufficient evidence. No installed-user binary identity, release provenance or exact match to users' shipments is claimed. Debug output may predate HEAD.

## 7. Limits

This is a minimal fixture, not protection against arbitrary file owners, forged functions, trigger removal or malicious schemas. The callback tests numeric keys only. Real GUIDs, canonical type checks, mutation plans, command transactions, shared-table guards, exception cleanup and old binaries require integration proof. The destructive pooling control must run only on disposable files.

## 8. Recommended architecture

Keep posting connections private and Pooling=False. Register a fresh inactive raw callback on every physical open before guarded SQL. Check registration return code, effective flags and settings. Fail closed on mismatch. Use a side-effect-free, non-reentrant, null-safe predicate restricted to an exact authorized mutation set. Never expose a secret or perform database work inside it. Bind only within an authorized transaction, revoke before commit and again in finally, and dispose the physical connection. Do not rely on Close for pooled handles. Initialize startup, backup and restore handles through the same reviewed bootstrap with only necessary permissions. Validate imported schema before attaching authority. Do not weaken trusted_schema if the callback cannot pass innocuous-function review.

## 9. Outstanding acceptance gates

1. Obtain the actual distributed x64 artifact, record release identity, inspect its dependency manifest, hash deployed and loaded modules and repeat this probe against those exact files. Repeat per supported distribution or changed module.
2. Q1-06. Exercise real EF SQL and old executable on isolated copies, named alternate keys, cascades, UPSERT, shared-table legitimate changes, anonymous billing, startup migrations, seed and post-restore audit.
3. Q1-07. Verify all real connection factories, forced errors, cancellation, rollback, reopen, authorization revocation and concurrent handles. Assert no armed handle can enter any pool. Test a stale borrower after each failure.
4. Review the native flag assertion with real callback inputs, malicious schema calls, GUID identity, NULL/type confusion, operation phase, amount, owner and row checks. Verify trigger manifest before arming.

## Reproduction appendix

Use a fresh empty directory outside the repository. Copy the four managed files from the app output and the win-x64 native DLL from its runtimes subdirectory into that directory. Use the files below and run dotnet run with a local .NET 10 SDK. No package references or store paths are required. Compare output to the tables including the deliberately successful stale-pool insert. The probe prints observations, so exit code alone is insufficient.

### probe.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><NuGetAudit>false</NuGetAudit><RestoreSources>$(MSBuildProjectDirectory)</RestoreSources></PropertyGroup><ItemGroup><Reference Include="Microsoft.Data.Sqlite.dll;SQLitePCLRaw.core.dll;SQLitePCLRaw.batteries_v2.dll;SQLitePCLRaw.provider.e_sqlite3.dll"/><None Update="e_sqlite3.dll" CopyToOutputDirectory="Always"/></ItemGroup></Project>
```

### Program.cs

```csharp
using SQLitePCL;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Security.Cryptography;
string file=Path.GetFullPath(Guid.NewGuid()+".db");
Console.WriteLine(file);
SqliteConnection New(bool pool=false)=>new($"Data Source={file};Pooling={pool};Cache=Private");
object Q(SqliteConnection c,string s){using var m=c.CreateCommand();m.CommandText=s;return m.ExecuteScalar();}
void Open(SqliteConnection c){
 c.Open();Q(c,"pragma trusted_schema=off;pragma recursive_triggers=on;pragma foreign_keys=on;");
 var flags=string.Join(",",new[]{"trusted_schema","recursive_triggers","foreign_keys"}.Select(p=>Q(c,"pragma "+p)));
 Console.WriteLine(flags);if(flags!="0,1,1")throw new Exception();
}
void Reg(SqliteConnection c,Func<int> get){
 int rc=raw.sqlite3_create_function(c.Handle,"permit",1,0x200000,null,(ctx,state,arg)=>{
 int key=get();if(key<0)raw.sqlite3_result_null(ctx);else raw.sqlite3_result_int(ctx,key>0&&raw.sqlite3_value_int64(arg[0])==key?1:0);
 });Console.WriteLine("rc="+rc+" flags="+Q(c,"select flags from pragma_function_list where name='permit'"));
}
void Try(SqliteConnection c,string label,string s){
 try{Q(c,s);Console.WriteLine(label+" OK");}catch(SqliteException e){Console.WriteLine(label+" "+e.SqliteExtendedErrorCode+" "+e.Message);}
}
using var a=New();Open(a);
Console.WriteLine(Q(a,"select sqlite_version()||' '||sqlite_source_id()"));
foreach(ProcessModule m in Process.GetCurrentProcess().Modules)if(m.ModuleName.Contains("sqlite",StringComparison.OrdinalIgnoreCase))Console.WriteLine(m.FileName+" "+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(m.FileName))));
Console.WriteLine(typeof(SqliteConnection).Assembly.FullName);
Console.WriteLine(typeof(raw).Assembly.FullName);
Q(a,@"create table ledger(id integer primary key,k integer unique,amount integer) strict;
create table notes(v text);
create trigger ins before insert on ledger begin
select case when permit(new.k) is not 1 or new.amount is not 500 then raise(abort,'guard') end;
select case when exists(select 1 from ledger where k=new.k or id=new.id) then raise(abort,'collision') end;end;
create trigger upd before update on ledger begin select raise(abort,'immutable');end;
create trigger del before delete on ledger begin select raise(abort,'immutable');end;");
string I(int id,int k)=>$"insert into ledger values({id},{k},500)";
Try(a,"missing",I(1,7));
a.CreateFunction<int,int>("permit",x=>1,false);
Try(a,"managed",I(1,7));
int key=0;Reg(a,()=>key);
Try(a,"inactive",I(1,7));key=-1;Try(a,"null",I(1,7));key=7;
Try(a,"wrong",I(1,8));Try(a,"amount","insert into ledger values(1,7,501)");
Try(a,"authorized",I(1,7));Try(a,"update","update ledger set amount=1");Try(a,"delete","delete from ledger");
Try(a,"unique","insert or replace into ledger values(2,7,500)");key=8;Try(a,"pk","insert or replace into ledger values(1,8,500)");
using var b=New();Open(b);Try(b,"independent",I(2,8));Try(b,"notes","insert into notes values('ok')");
Reg(b,()=>0);Try(b,"independent inactive",I(2,8));
key=0;Try(a,"revoked",I(2,8));key=8;a.Close();Open(a);Try(a,"reopened",I(2,8));Reg(a,()=>0);Try(a,"reset",I(2,8));
Console.WriteLine("before pool "+Q(a,"select group_concat(id||':'||k||':'||amount) from ledger"));
using(var fresh=New()){
 Open(fresh);Reg(fresh,()=>8);fresh.Close();Open(fresh);Try(fresh,"raw reopen",I(2,8));
 Reg(fresh,()=>0);Try(fresh,"startup inactive",I(2,8));
 using var copy=new SqliteConnection($"Data Source={file}.copy;Pooling=False;Cache=Private");
 Open(copy);fresh.BackupDatabase(copy);copy.Close();Open(copy);
 Try(copy,"restore missing",I(2,8));Reg(copy,()=>0);Try(copy,"restore inactive",I(2,8));
 Try(copy,"restore note","insert into notes values('restore')");
 Reg(copy,()=>8);Try(copy,"restore active",I(2,8));Reg(copy,()=>0);
}
foreach(bool cleanup in new[]{false,true}){
 using var p=New(true);Open(p);var h=p.Handle;int token=cleanup?10:9;Reg(p,()=>token);
 if(cleanup)token=0;p.Close();
 using var n=New(true);Open(n);Console.WriteLine("same handle "+ReferenceEquals(h,n.Handle));Try(n,cleanup?"revoked pool":"raw pool",I(cleanup?4:3,cleanup?10:9));
 Reg(n,()=>0);Try(n,"bound inactive",I(5,11));
}
Console.WriteLine("end "+Q(a,"select group_concat(id||':'||k||':'||amount) from ledger"));
SqliteConnection.ClearAllPools();
```

## 10. Supplemental closure verification

### Root cause and decision boundary

The previous raw callback was registered on a physical SQLite connection. Closing the logical borrower left both the registration and its captured active token reachable on a reused handle. The previous positive leak control succeeded with the old key. SQLite did not transmit authority to an independent handle. The supplemental proof tests prevention by eliminating reuse and independently revoking the capability. It does not certify pooled callbacks.

### Production factory inventory

**Universal nonpooling is unproved and currently unenforced.** The same provider parsed a Data Source only connection string with Pooling=True. The source scan found these paths in production src.

| Entry point | Observation and bypass assessment |
|---|---|
| [DependencyInjection.AddInfrastructure](../src/Kirana.Infrastructure/DependencyInjection.cs#L25) | UseSqlite supplies Data Source only. Scoped IKiranaDbContext aliases that context. SaleService:374, CustomerCreditService:102 and SalesReturnService:268 save directly through this path. This is a current bypass of the proposed exclusive writer factory. No production Phase 19A executor exists. |
| [App startup](../src/Kirana.App/App.xaml.cs#L110) and [maintenance](../src/Kirana.Infrastructure/Maintenance/SqliteDatabaseMaintenanceService.cs#L63) | Migration and seed use DI. Maintenance obtains the EF connection at lines 63, 125, 172. These inherit its settings and must never borrow financial authority. |
| [Design-time factory](../src/Kirana.Infrastructure/Persistence/KiranaDbContextFactory.cs#L29) | Data Source only, pooling default. Tooling must stay outside the posting protocol. |
| [Backup service](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs#L277) | Backup source, destination and integrity connection use ExclusiveConnectionString with Pooling=False at line 290. |
| [Restore service](../src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs#L202) | Restore audit and count connections use the same nonpooled helper. Raw restore audit bypasses EF interception. Clearing pools on swap is insufficient for authorization. |

### Permanent constraints

1. Require one private physical connection per posting attempt with explicit Pooling=False and Cache=Private. Reject missing or effective pooled configuration before opening. Assert connection identity through EF enlistment, sequence, stock, audit and commit. No generic DI posting, shared handles, raw fallback, reopen or context reuse. A retry gets a new attempt context.
2. On each open verify the three security settings and native flags from sections 2–4. Register inactive before any guarded SQL. Bind the exact operation, row scope and phase only inside the owned transaction. No arbitrary SQL or concurrent commands while armed.
3. Revoke before commit and unconditionally in finally before rollback/cleanup on every exception or cancellation. Use noncancelable cleanup with nested finally disposal even if rollback or disposal fails. Quarantine uncertain state, close the physical connection and reconcile commit outcome via a fresh inactive connection. Never issue another payment automatically.
4. Force all other entry points to operate without posting authority. Require independent registration for legitimate shared-table operations, fail closed for absent or invalid predicates and keep existing trust settings. Enforce routing with architecture checks and runtime connection instrumentation.

### Supplemental run and observations

Executed in a separate X64 .NET 10 console process using nine fresh GUID-named files, the application Debug modules and the appendix project. No store database or production application was opened. All five loaded module hashes and SQLite 3.53.4 source ID matched section 1. Debug Kirana.App.deps.json SHA-256 was 8C6A14B8177228A56F7A1973F05980B290A75CB2E9EE3C1CB53FEC9E04D2C0AF.

Every case verified trusted_schema OFF, recursive_triggers ON and foreign_keys ON at each open. The nonpooled predicate registered with flags 2097152. The synthetic ledger deliberately has no uniqueness constraint, so a duplicate key cannot conceal an authorization leak. Rows below show ledger count, sequence value, saved business count, success audit count and deferred child count after reopening.

| Path | Observed event | Durable state | Cleanup |
|---|---|---|---|
| Success | Same-key insert rejected inside transaction after disarm, then commit | 1,1,1,1,0 | Pass |
| Validation rejection | Explicit validation exception while armed | 0,0,0,0,0 | Pass |
| Trigger rejection | Wrong key after valid insert, 1811 | 0,0,0,0,0 | Pass |
| Save failure | Duplicate unique value, 2067 | 0,0,0,0,0 | Pass |
| Audit failure | Audit CHECK, 275 | 0,0,0,0,0 | Pass |
| Cancellation | CancellationToken exception after data save | 0,0,0,0,0 | Pass |
| Sequence failure | Counter CHECK, 275 | 0,0,0,0,0 | Pass |
| Commit exception | Deferred FK violation at Commit, 787 | 0,0,0,0,0 | Pass |
| Forced disposal | Disposed while armed with transaction pending | 0,0,0,0,0 | Pass |

On each still-open connection after commit or rollback both key 7 and key 8 failed with guard 1811. Forced disposal instead exercised immediate handle shutdown. All nine retained SafeHandles reported IsClosed and invoking SQL on each disposed wrapper failed. No invalid native pointer was dereferenced. Each new nonpooled connection denied key 7 before registration. After inactive binding, deliberately changing the retired token back to 7 could authorize neither key on the new handle. A separate pooling-enabled observer on each disposable file got a different handle and no predicate. No armed handle was observed in that pool. This result is limited to this fixture.

The proof exercises provider commands, synthetic counters and audit, cooperative cancellation and a definite commit failure. It does not exercise EF SaveChanges, production permissions, interrupted native I/O, rollback failure, or ambiguous commit recovery.

### Release identity remains open

No distributable was located in the inspected repository including ignored outputs, surrounding project tree or searched Desktop/Downloads paths. The available app binaries were Debug. Release class-library outputs and Windows App SDK support packages do not establish a shipped app identity. Release package name/version, architecture, dependency manifest, managed/native hashes and loaded release hashes remain unverified. Obtain the actual distribution, inventory these values, verify its loaded paths and repeat both controls and the nine cases against its binaries.

### Remaining integration gates

| Gate | Required proof on disposable copies |
|---|---|
| Q1-06 EF and old executable | Capture EF-generated inserts, updates, generated keys and all intermediate saves. Confirm current authorized writes succeed and a prior executable cannot post protected facts or mutate projections. |
| Q1-06 constraints | Exercise every alternate and filtered unique key, REPLACE, UPSERT DO UPDATE, cascades and indirect FK actions. Verify unchanged protected rows and normal unrelated edits. |
| Q1-06 application | Exercise anonymous POS without elevated privileges, startup migration and seed, backup/restore and raw restore audit under the real triggers. |
| Q1-07 routing | Instrument DI, design tooling, maintenance, backup, restore and every writer including retries. Reject implicit/default pooling for posting. Prove only the approved factory arms a handle. |
| Q1-07 failures | Repeat all nine cases on production EF boundaries plus cancellation during waits, cleanup exceptions, uncertain commit, permission revocation and connection reopen. Verify fresh lookup and no stale capability. |
| Q1-07 concurrency | Hold simultaneous independently authorized and inactive connections. Race commands and inspect pooled borrowers after faults. Verify no cross-key or cross-handle authorization and no duplication. |

### Supplemental reproduction

In a fresh temporary directory use the earlier probe.csproj and DLL copying instructions. Replace only the disposable Program.cs with this executed fixture. Run dotnet run. Every case must print PASS. The pooling-enabled observer is never armed.

```csharp
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Diagnostics;
using System.Security.Cryptography;
void Check(bool ok){if(!ok)throw new Exception("assertion failed");}
object Q(SqliteConnection c,string sql,SqliteTransaction t=null){using var cmd=c.CreateCommand();cmd.CommandText=sql;cmd.Transaction=t;return cmd.ExecuteScalar();}
void Open(SqliteConnection c){
 c.Open();Q(c,"pragma trusted_schema=off;pragma recursive_triggers=on;pragma foreign_keys=on");
 foreach(var p in new[]{"trusted_schema","recursive_triggers","foreign_keys"})Check((long)Q(c,"pragma "+p)==(p=="trusted_schema"?0:1));
}
void Bind(SqliteConnection c,Func<long> read){
 Check(raw.sqlite3_create_function(c.Handle,"permit",1,0x200000,null,(ctx,state,args)=>raw.sqlite3_result_int(ctx,read()==raw.sqlite3_value_int64(args[0])&&read()>0?1:0))==0);
 Check((long)Q(c,"select flags from pragma_function_list where name='permit'")==0x200000);
}
void Deny(SqliteConnection c,int k,bool missing=false,SqliteTransaction t=null){
 try{Q(c,$"insert into l values({k})",t);throw new Exception("leak");}
 catch(SqliteException e)when(missing?e.Message.Contains("no such function: permit"):e.SqliteExtendedErrorCode==1811&&e.Message.Contains("guard")){}
}
Console.WriteLine("Default pool="+new SqliteConnectionStringBuilder("Data Source=unused").Pooling+" "+System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
foreach(var test in new[]{"ok","validation","trigger","save","audit","cancel","sequence","commit","dispose"}){
 var file=Path.GetFullPath(Guid.NewGuid()+".db");
 var cs="Data Source="+file+";Pooling=False;Cache=Private";
 var c=new SqliteConnection(cs);Check(!new SqliteConnectionStringBuilder(c.ConnectionString).Pooling);Open(c);
 var h=c.Handle;
 if(test=="ok"){
 Console.WriteLine(Q(c,"select sqlite_version()||' '||sqlite_source_id()"));
 foreach(ProcessModule m in Process.GetCurrentProcess().Modules)if(m.ModuleName.Contains("sqlite",StringComparison.OrdinalIgnoreCase))Console.WriteLine(m.ModuleName+" "+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(m.FileName))));
 }
 Q(c,@"create table l(k integer) strict; create trigger protect before insert on l when permit(new.k) is not 1 begin select raise(abort,'guard');end;
 create table seq(n integer check(n<=1));insert into seq values(0);create table a(n integer check(n=1));create table s(n integer unique);create table child(n integer references s(n) deferrable initially deferred);");
 long key=0;Bind(c,()=>Interlocked.Read(ref key));Deny(c,7);
 var tx=c.BeginTransaction(deferred:false);string result="";bool done=false;
 try{
 Interlocked.Exchange(ref key,7);
 if(test=="validation")throw new InvalidDataException();
 Q(c,"update seq set n="+(test=="sequence"?2:1),tx);
 Q(c,"insert into l values(7)",tx);
 if(test=="trigger")Q(c,"insert into l values(8)",tx);
 Q(c,"insert into s values(1)",tx);
 if(test=="save")Q(c,"insert into s values(1)",tx);
 if(test=="cancel")new CancellationToken(true).ThrowIfCancellationRequested();
 Q(c,"insert into a values("+(test=="audit"?0:1)+")",tx);
 if(test=="commit")Q(c,"insert into child values(2)",tx);
 if(test=="dispose"){c.Dispose();result="disposed";}
 else{
 Interlocked.Exchange(ref key,0);Deny(c,7,false,tx);
 tx.Commit();done=true;result="success";
 }
 }catch(SqliteException e){result=e.SqliteExtendedErrorCode.ToString();}
 catch(OperationCanceledException){result="cancel";}
 catch(InvalidDataException){result="validation";}
 finally{
 Interlocked.Exchange(ref key,0);
 if(c.State==System.Data.ConnectionState.Open){
 if(!done)tx.Rollback();
 Deny(c,7);Deny(c,8);
 }
 tx.Dispose();c.Dispose();
 }
 Check(result==(test switch{"ok"=>"success","sequence" or "audit"=>"275","save"=>"2067","trigger"=>"1811","commit"=>"787","dispose"=>"disposed",_=>test}));
 Check(h.IsClosed&&key==0);
 try{Q(c,"insert into l values(7)");throw new Exception("disposed write");}catch(InvalidOperationException){}
 using var next=new SqliteConnection(cs);Open(next);Check(!ReferenceEquals(h,next.Handle));Deny(next,7,true);
 long nextKey=0;Bind(next,()=>nextKey);key=7;Deny(next,7);Deny(next,8);key=0;
 var totals=Q(next,"select (select count(*) from l)||','||(select n from seq)||','||(select count(*) from s)||','||(select count(*) from a)||','||(select count(*) from child)");
 Check((string)totals==(done?"1,1,1,1,0":"0,0,0,0,0"));
 using var pool=new SqliteConnection(cs.Replace("False","True"));Open(pool);Check(!ReferenceEquals(h,pool.Handle));Deny(pool,7,true);
 Console.WriteLine(test+" "+result+" "+totals+" closed="+h.IsClosed+" PASS");
}
SqliteConnection.ClearAllPools();
```

**CONDITIONAL — Safe architecture demonstrated, release or integration proof remains.**
