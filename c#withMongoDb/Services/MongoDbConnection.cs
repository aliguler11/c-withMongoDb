using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_withMongoDb.Services
{
    public class MongoDbConnection
    {
        private IMongoDatabase _database;
        public MongoDbConnection()
        {
            var client = new MongoClient("mongodb://localhost:27017"); //sunucuya baglanmaya calısıoz
            _database = client.GetDatabase("DbCustomer"); //verıtabanına baglanıoz. _database DbCustomer'ı temsıl edıyor.
        }
        public IMongoCollection <BsonDocument> GetCustomersCollection()
        {
            return _database.GetCollection< BsonDocument >("Customers"); //customer koleksıyonunu getırdı.
        }

    }
}
