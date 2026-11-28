using Dapper;
namespace NameStudio.Infrastructure.Database;
public sealed class DatabaseInitializer(DatabaseContext db)
{
 public static readonly Guid DefaultWorldId=Guid.Parse("00000000-0000-0000-0000-000000000001");
 public async Task InitializeAsync()
 {
  await using var c=await db.OpenAsync();
  await c.ExecuteAsync("PRAGMA journal_mode=WAL;");
  await using var tx=c.BeginTransaction();
  var version=await c.ExecuteScalarAsync<int>("PRAGMA user_version;",transaction:tx);
  if(version>1)throw new InvalidOperationException("Unsupported database version");
  if(version==0)
  {
   await c.ExecuteAsync("""
   CREATE TABLE Worlds(Id TEXT PRIMARY KEY,Name TEXT NOT NULL,CurrentYear INTEGER NOT NULL,Description TEXT NOT NULL,CreatedAt TEXT NOT NULL,UpdatedAt TEXT NOT NULL);
   CREATE TABLE Persons(
    Id TEXT PRIMARY KEY,WorldId TEXT NOT NULL,GivenName TEXT NOT NULL,MiddleName TEXT NOT NULL,FamilyName TEXT NOT NULL,FullName TEXT NOT NULL,
    ChineseGivenName TEXT NOT NULL,ChineseMiddleName TEXT NOT NULL,ChineseFamilyName TEXT NOT NULL,ChineseName TEXT NOT NULL,
    Gender INTEGER NOT NULL CHECK(Gender IN(0,1,2)),BirthYear INTEGER NOT NULL,DeathYear INTEGER CHECK(DeathYear>=BirthYear),
    CountryCode TEXT NOT NULL,CultureCode TEXT NOT NULL,City TEXT NOT NULL,Occupation TEXT NOT NULL,SocialClass TEXT NOT NULL,Remark TEXT NOT NULL,CreatedAt TEXT NOT NULL,UpdatedAt TEXT NOT NULL,
    UNIQUE(WorldId,Id),FOREIGN KEY(WorldId) REFERENCES Worlds(Id) ON DELETE CASCADE);
   CREATE TABLE RelationshipTypes(Id TEXT PRIMARY KEY,Name TEXT NOT NULL,InverseTypeId TEXT NOT NULL,Category INTEGER NOT NULL,IsSymmetric INTEGER NOT NULL,IsSystem INTEGER NOT NULL,
    FOREIGN KEY(InverseTypeId) REFERENCES RelationshipTypes(Id) DEFERRABLE INITIALLY DEFERRED);
   CREATE TABLE Relationships(Id TEXT PRIMARY KEY,WorldId TEXT NOT NULL,SourcePersonId TEXT NOT NULL,TargetPersonId TEXT NOT NULL,RelationshipTypeId TEXT NOT NULL,StartYear INTEGER,EndYear INTEGER,Strength INTEGER NOT NULL CHECK(Strength BETWEEN 0 AND 100),Remark TEXT NOT NULL,CreatedAt TEXT NOT NULL,UpdatedAt TEXT NOT NULL,
    CHECK(SourcePersonId<>TargetPersonId),CHECK(EndYear>=StartYear),
    FOREIGN KEY(WorldId,SourcePersonId) REFERENCES Persons(WorldId,Id) ON DELETE CASCADE,
    FOREIGN KEY(WorldId,TargetPersonId) REFERENCES Persons(WorldId,Id) ON DELETE CASCADE,
    FOREIGN KEY(RelationshipTypeId) REFERENCES RelationshipTypes(Id));
   CREATE INDEX IX_Person_Name ON Persons(WorldId,ChineseName);
   CREATE INDEX IX_Person_Original ON Persons(WorldId,FullName);
   CREATE INDEX IX_Rel_Source ON Relationships(SourcePersonId);
   CREATE INDEX IX_Rel_Target ON Relationships(TargetPersonId);
   CREATE UNIQUE INDEX UX_Rel_Active ON Relationships(SourcePersonId,TargetPersonId,RelationshipTypeId) WHERE EndYear IS NULL;
   PRAGMA user_version=1;
   """,transaction:tx);
  }
  var now=DateTime.UtcNow.ToString("O");
  await c.ExecuteAsync("INSERT OR IGNORE INTO Worlds VALUES(@id,'默认历史世界',1650,'17世纪',@now,@now)",new{id=DefaultWorldId.ToString("D"),now},tx);
  await c.ExecuteAsync("""
   INSERT OR IGNORE INTO RelationshipTypes VALUES
   ('parent','父母','child',0,0,1),('child','子女','parent',0,0,1),
   ('spouse','配偶','spouse',1,1,1),('friend','朋友','friend',3,1,1),
   ('enemy','仇敌','enemy',5,1,1),('teacher','老师','student',3,0,1),
   ('student','学生','teacher',3,0,1);
   """,transaction:tx);
  await tx.CommitAsync();
 }
}
