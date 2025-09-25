namespace CMART.GAMES.CORE
{
    // IStudentStoreDatabaseSettings defines the structure for database settings.
    public interface IStudentStoreDatabaseSettings
    {
        // Name of the MongoDB collection for students.
        string studentsCollectionName { get; set; }
        string ConnectionString { get; set; }
        string DatabaseName { get; set; }
    }
}
