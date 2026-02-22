using c_withMongoDb.Entities;
using c_withMongoDb.Services;
using MongoDB.Bson;
using MongoDB.Driver;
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

            var document = new BsonDocument //yenı verılerı gırıyoruz
            {
                { "CustomerName", customer.CustomerName },
                { "CustomerSurame", customer.CustomerSurname },
                { "CustomerCity", customer.CustomerCity },
                { "CustomerBalance", customer.CustomerBalance },
                { "CustomerShoppingCount", customer.CustomerShoppingCount }

            };
            customerCollection.InsertOne(document); //ekle komutu.
        }

        public List<Customer> GetAllCustomer()
        {
            var connection = new MongoDbConnection();
            var customerCollection = connection.GetCustomersCollection(); //tabloya baglandık
            var customers = customerCollection.Find(new BsonDocument()).ToList(); //mongodb'dekı verılerı customer'a aldık
            List<Customer> customerList = new List<Customer>(); //boş customerlıst olusturduk
            foreach (var c in customers)
            {


                customerList.Add(new Customer
                {


                    CustomerId = c["_id"].ToString(),
                    CustomerBalance = decimal.Parse(c["CustomerBalance"].ToString()),
                    CustomerCity = c["CustomerCity"].ToString(),
                    CustomerName = c["CustomerName"].ToString(),
                    CustomerShoppingCount = int.Parse(c["CustomerShoppingCount"].ToString()),
                    CustomerSurname = c["CustomerSurame"].ToString()
                });

                //customer'dakı verılerı bos olan customerlıst'e yazdık.
            }
            return customerList;


        }
        public void DeleteCustomer (string id)
        {

            var connection = new MongoDbConnection();
            var customerCollection = connection.GetCustomersCollection(); //tabloya erıstık
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            customerCollection.DeleteOne(filter);
            
        }
        public void UpdateCostumer(Customer customer)
        {
            var connection = new MongoDbConnection();
            var customerCollection= connection.GetCustomersCollection();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(customer.CustomerId));
            var updatedValue = Builders<BsonDocument>.Update
                .Set("CustomerName", customer.CustomerName)
                .Set("CustomerSurame", customer.CustomerSurname)
                .Set("CustomerCity", customer.CustomerCity)
                .Set("CustomerBalance", customer.CustomerBalance)
                .Set("CustomerShoppingCount", customer.CustomerShoppingCount);
            customerCollection.UpdateOne(filter, updatedValue);



        }





    }
}
