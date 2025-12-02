using CoursesMongoDB.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace CoursesMongoDB.Data
{
    public class MongoCRUD
    {
        private IMongoDatabase db;



        public MongoCRUD(string database)
        {   // my conection string mongodb+srv://robinadmin:admin123456@robincluster.vsq9khl.mongodb.net/?appName=RobinCluster
            //if database does not exist, it gets created
            var client = new MongoClient("mongodb+srv://robinadmin:admin123456@robinscluster.oexvm8i.mongodb.net/?appName=RobinsCluster");
            db = client.GetDatabase(database);
        }


        //create - add
        public async Task<Courses> AddCourse(string table, Courses course)
        {
            //add to collection
            var collection = db.GetCollection<Courses>(table);
            await collection.InsertOneAsync(course);
            //return collection.AsQueryable().ToList();
            return course;
        }

        //GetAll - READ
        public async Task<List<Courses>> GetAllCourse(string collectionToUse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var course = await collection.AsQueryable().ToListAsync();
            return course;
        }

        //GetbyID
        public async Task<Courses> GetCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var course = await collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return course;
        }

        //update
        public async Task<Courses> UpdatedCourse(string collectionToUse, string id, Courses updatedCourse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);

            updatedCourse.Id = id;
            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedCourse);

            if (result.MatchedCount == 0)
            {
                return null;
            }
            return updatedCourse;
        }

        //Delete
        public async Task<string> DeleteCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Course was deleted..";
        }

    }
}
