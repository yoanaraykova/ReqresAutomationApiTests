using NUnit.Framework;
using RestSharp;
using System.Net;

namespace ApiTests
{
    [TestFixture]
    public class ReqResApiTests
    {
        private const string BaseUrl = "https://reqres.in/api";
        private const string apiKey = "reqres-free-v1";

        //Get 
        [Test]
        public void GetUsers_ShouldReturnListOfUsers()
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("users", Method.Get);

            request.AddHeader("x-api-key", apiKey);

            var response = client.Execute(request);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GET request failed!");

        }
        //Post
        [Test]
        public void CreateUser_ShouldReturnCreatedUser()
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("users", Method.Post);

            request.AddHeader("x-api-key", apiKey);
            request.AddHeader("Content-Type", "application/json");

            var body = @"{

            ""username"":""raykovaYoana"",
            ""email"":""rayovayoana810@gmal.com"",
            ""password"":""123456""}";
            request.AddStringBody(body, DataFormat.Json);

            var response = client.Execute(request);

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "POST request failed!");
            Assert.IsTrue(response.Content.Contains("rayovayoana810@gmal.com"), "Response does not contain the created user's email.");
        }
        //Get by Id
        [Test]
        public void GetUserById_ShouldReturnUser()
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("users/1", Method.Get);

            request.AddHeader("x-api-key", apiKey);

            var response = client.Execute(request);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GET by ID request failed!");
            Assert.IsTrue(response.Content.Contains("\"id\":1"), "Response does not contain the correct user ID.");

        }
        //Delete
        [Test]
       public void DeleteUser_ShouldReturnNoContent()
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("users/1", Method.Delete);

            request.AddHeader("x-api-key", apiKey);

            var response = client.Execute(request);
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode, "DELETE request failed!");
        }

    }
}

