using c_withMongoDb.Entities;
using c_withMongoDb.Services;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace c_withMongoDb
{
    public class CustomerOperation
    {
        public void AddCustomer(Customer customer)
        {
            var connection = new MongoDbConnection(); //verıtabanına gıttık
            var customerCollection = connection.GetCustomersCollection();//tabloya gıttık

            var document = new BsonDocument
            {
                { "CustomerName", customer.CustomerName },
                { "CustomerSurame", customer.CustomerSurname },
                { "CustomerCity", customer.CustomerCity },
                { "CustomerBalance", customer.CustomerBalance },
                { "CustomerShoppingCount", customer.CustomerShoppingCount }

            };
            customerCollection.InsertOne(document);
        }
    }
}
