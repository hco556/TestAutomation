using ApiServices;
using ApiServices.DTOs.Petstore;
using ApiServices.Services;
using Core.Utilities;
using FluentAssertions;
using NUnit.Framework;
using Reqnroll;

namespace TA.Tests.StepDefinitions.API
{
    [Binding]
    public class PetstoreSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private PetstorePetServices _petService = null!;
        private PetStoreStoreServices _storeService = null!;
        private PetstoreUserServices _userService = null!;

        private Pet? _currentPet;
        private List<Pet>? _petList;
        private Order? _currentOrder;
        private User? _currentUser;
        private Dictionary<string, int>? _inventory;
        private string? _sessionToken;
        private int _lastStatusCode;
        private string? _apiKey;

        public PetstoreSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _petService = new PetstorePetServices();
            _storeService = new PetStoreStoreServices();
            _userService = new PetstoreUserServices();
        }

        [Given(@"I am using the Petstore API")]
        public void GivenIAmUsingPetstoreAPI()
        {
            _petService = new PetstorePetServices();
        }

        #region AuthenticationSteps

        [Given(@"I have a valid API key")]
        public void GivenIHaveValidApiKey()
        {
            _apiKey = "special-key";
            Logger.Info("Valid API key set");
        }

        [Given(@"I have an invalid API key")]
        public void GivenIHaveInvalidApiKey()
        {
            _apiKey = "invalid-key-12345";
            Logger.Info("Invalid API key set");
        }

        [Given(@"I do not have an API key")]
        public void GivenIDoNotHaveApiKey()
        {
            _apiKey = null;
            Logger.Info("No API key set");
        }

        [Given(@"I authenticate with API key ""(.*)""")]
        public void GivenIAuthenticateWithApiKey(string apiKey)
        {
            _apiKey = apiKey;

            // Set API key on all services if they exist in context
            if (_scenarioContext.TryGetValue<PetstorePetServices>("PetService", out var petService))
            {
                petService.SetApiKey(apiKey);
            }

            Logger.Info($"Authenticated with API key: {apiKey}");
        }

        [When(@"I set the API key to ""(.*)""")]
        public void WhenISetApiKeyTo(string apiKey)
        {
            _apiKey = apiKey;
            _petService?.SetApiKey(apiKey);
            Logger.Info($"API key set to: {apiKey}");
        }

        [When(@"I clear the API key")]
        public void WhenIClearApiKey()
        {
            _apiKey = null;
            _petService?.ClearApiKey();
            Logger.Info("API key cleared");
        }

        #endregion

        #region PetSteps

        [When(@"I add a new pet with name ""(.*)"" and status ""(.*)""")]
        public async Task WhenIAddNewPet(string name, string status)
        {
            var pet = new Pet
            {
                Id = new Random().Next(1, 9),
                Name = name,
                Status = status,
                PhotoUrls = new List<string> { "http://example.com/photo.jpg" },
                Category = new Category { Id = 1, Name = "Dogs" },
                Tags = new List<Tag> { new Tag { Id = 1, Name = "friendly" } }
            };

            try
            {
                _currentPet = await _petService.AddPetAsync(pet);
                _lastStatusCode = _petService.LastStatusCode;
                _scenarioContext[$"Pet_{name}"] = _currentPet;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [Given(@"a pet with name ""(.*)"" exists in the store")]
        public async Task GivenPetExists(string name)
        {
            await WhenIAddNewPet(name, "available");
        }

        [When(@"I get the pet by its ID")]
        public async Task WhenIGetPetById()
        {
            try
            {
                _currentPet = await _petService.GetPetByIdAsync(_currentPet!.Id);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I try to get a pet with ID (.*)")]
        public async Task WhenITryToGetPetById(long id)
        {
            try
            {
                _currentPet = await _petService.GetPetByIdAsync(id);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I update the pet name to ""(.*)""")]
        public async Task WhenIUpdatePetName(string newName)
        {
            _currentPet?.Name = newName;

            try
            {
                _currentPet = await _petService.UpdatePetAsync(_currentPet);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I update the pet ""(.*)"" status to ""(.*)""")]
        public async Task WhenIUpdatePetStatus(string petName, string newStatus)
        {
            var pet = _scenarioContext[$"Pet_{petName}"] as Pet;
            pet!.Status = newStatus;

            try
            {
                await _petService.UpdatePetAsync(pet);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I search for pets with status ""(.*)""")]
        public async Task WhenISearchPetByStatus(string status)
        {
            var petStatus = Enum.Parse<PetStatus>(status, ignoreCase: true);

            try
            {
                await Task.Delay(500);

                _petList = await _petService.FindPetsByStatusesAsync(petStatus);
                _lastStatusCode = _petService.LastStatusCode;

                Logger.Info($"Search returned {_petList?.Count ?? 0} pets with status {status}.");
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
                Logger.Error($"Failed to search pets by status '{status}': {ex.Message}");
            }
        }

        [When(@"I delete the pet")]
        public async Task WhenIDeletePet()
        {
            try
            {
                await _petService.DeletePetAsync(_currentPet!.Id);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [Given(@"multiple pets exist with different statuses")]
        public async Task GivenMultiplePetsExist()
        {
            await WhenIAddNewPet("AvailablePet", "available");
            await WhenIAddNewPet("PendingPet", "pending");
            await WhenIAddNewPet("SoldPet", "sold");
        }

        #endregion

        #region StoreSteps

        [When(@"I request the store inventory")]
        public async Task WhenIRequestStoreInventory()
        {
            try
            {
                _inventory = await _storeService.GetInventoryAsync();
                _lastStatusCode = _storeService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I place an order for the pet with quantity (.*)")]
        public async Task WhenIPlaceOrder(int quantity)
        {
            var order = new Order
            {
                Id = new Random().Next(1, 1000),
                PetId = _currentPet!.Id,
                Quantity = quantity,
                ShipDate = DateTime.UtcNow.AddDays(7),
                Status = "placed",
                Complete = false
            };

            try
            {
                _currentOrder = await _storeService.PlaceOrder(order);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I place an order for the pet ""(.*)""")]
        public async Task WhenIPlaceOrderForPet(string name)
        {
            var pet = _scenarioContext[$"Pet_{name}"] as Pet;
            _currentPet = pet;
            await WhenIPlaceOrder(1);
        }

        [When(@"I place an order for the pet as user ""(.*)""")]
        public async Task WhenIPlaceOrderForPetAsUser(string username)
        {
            await WhenIPlaceOrder(1);
            _scenarioContext[$"Order_User"] = username;
        }

        [When(@"I place an order with invalid order ID ""(.*)""")]
        public async Task WhenIPlaceInvalidOrder(int invalidId)
        {
            var order = new Order
            {
                Id = invalidId,
                PetId = 1,
                Quantity = 1,
                Status = "placed"
            };

            try
            {
                _currentOrder = await _storeService.PlaceOrder(order);
                _lastStatusCode = _storeService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [Given(@"an order exists in the system")]
        public async Task GivenOrderExists()
        {
            await GivenPetExists("OrderTestPet");
            await WhenIPlaceOrder(1);
        }

        [When(@"I get the order by its ID")]
        public async Task WhenIGetOrderById()
        {
            try
            {
                _currentOrder = await _storeService.GetOrderByIdAsync(_currentOrder.Id);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I try to get an order with ID (.*)")]
        public async Task WhenITryToGetOrderById(int orderId)
        {
            try
            {
                _currentOrder = await _storeService.GetOrderByIdAsync(orderId);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I delete the order")]
        public async Task WhenIDeleteOrder()
        {
            try
            {
                await _storeService.DeleteOrder(_currentOrder!.Id);
                _lastStatusCode = _petService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        #endregion

        #region UserSteps

        [Given(@"I create a user with username ""(.*)""")]
        public async Task WhenICreateUser(string username)
        {
            var user = new User
            {
                Id = new Random().Next(1, 10000),
                Username = username,
                FirstName = "test",
                LastName = "user",
                Email = $"{username}@example.com",
                Password = "testpass",
                Phone = "1234567890",
                UserStatus = 1
            };

            try
            {
                await _userService.CreateUserAsync(user);
                _currentUser = user;
                _lastStatusCode = _userService.LastStatusCode;
                _scenarioContext[$"User_{username}"] = user;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [Given(@"a user with username ""(.*)"" exists")]
        public async Task GivenUserExists(string username)
        {
            await WhenICreateUser(username);
        }

        [When(@"I get the user by username ""(.*)""")]
        public async Task WhenIGetUserByUsername(string username)
        {
            try
            {
                _currentUser = await _userService.GetUserByUsernameAsync(username);
                _lastStatusCode = _userService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I try to get user with username ""(.*)""")]
        public async Task WhenITryToGetUserByUsername(string username)
        {
            await WhenIGetUserByUsername(username);
        }

        [When(@"I update the user's email to ""(.*)""")]
        public async Task WhenIUpdateUserEmail(string newEmail)
        {
            _currentUser!.Email = newEmail;

            try
            {
                await _userService.UpdateUserAsync(_currentUser.Username, _currentUser);
                _lastStatusCode = _userService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I delete the user ""(.*)""")]
        public async Task WhenIDeleteUser(string username)
        {
            try
            {
                await _userService.DeleteUserAsync(username);
                _lastStatusCode = _userService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I create users with array:")]
        public async Task WhenICreateUsersWithArray(Table table)
        {
            var users = new List<User>();

            foreach (var row in table.Rows)
            {
                users.Add(new User
                {
                    Id = new Random().Next(1, 10000),
                    Username = row["Username"],
                    Email = row["Email"],
                    FirstName = row["FirstName"],
                    LastName = row["LastName"],
                    Password = "testpass",
                    Phone = "1234567890",
                    UserStatus = 1
                });
            }

            try
            {
                await _userService.CreateUsersWithArrayAsync(users);
                _lastStatusCode = _userService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)"" for Petstore")]
        public async Task WhenILogin(string username, string password)
        {
            try
            {
                _sessionToken = await _userService.LoginAsync(username, password);
                _lastStatusCode = _userService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        [When(@"I logout")]
        public async Task WhenILogout()
        {
            try
            {
                await _userService.LogoutAsync();
                _lastStatusCode = _userService.LastStatusCode;
            }
            catch (ApiException ex)
            {
                _lastStatusCode = ex.StatusCode;
            }
        }

        #endregion

        #region Assertions

        [Then(@"the response should be (.*)")]
        public void ThenStatusCodeShouldBe(int expectedStatusCode)
        {
            _lastStatusCode.Should().Be(expectedStatusCode,
                $"Expected status code {expectedStatusCode}, but got {_lastStatusCode}");
        }

        [Then(@"the pet should be created with name ""(.*)""")]
        public void ThenShouldBeCreated(string expectedName)
        {
            _currentPet.Should().NotBeNull();
            _currentPet!.Name.Should().Be(expectedName);
            _currentPet.Id.Should().BeGreaterThan(0);
        }

        [Then(@"the pet name should be ""(.*)""")]
        public void ThenThePetNameShouldBe(string expectedName)
        {
            _currentPet!.Name.Should().Be(expectedName);
        }

        [Then(@"the pet status should be ""(.*)""")]
        public void PetStatusShouldBe(string expectedStatus)
        {
            _currentPet?.Status.Should().Be(expectedStatus);
        }

        [Then(@"I should receive a list of available pets")]
        public void IShouldReceiveListOfAvailablePets()
        {
            _petList.Should().NotBeNull();
            _petList!.Should().NotBeEmpty();
        }

        [Then(@"I should receive a list of pets")]
        public void ThenIShouldReceiveListOfAnyPets()
        {
            _petList.Should().NotBeNull();
        }

        [Then(@"all pets should have status ""(.*)""")]
        public void ThenAllPetsShouldHaveStatus(string expectedStatus)
        {
            _petList!.Should().OnlyContain(p => p.Status == expectedStatus);
        }

        [Then(@"the pet should no longer exist")]
        public async Task ThePetShouldNoLongerExist()
        {
            try
            {
                await _petService.GetPetByIdAsync(_currentPet!.Id);
                Assert.Fail("Pet should not exist but was found.");
            }
            catch (ApiException ex)
            {
                ex.StatusCode.Should().Be(404);
            }
        }

        [Then(@"the pet ""(.*)"" should be in the results")]
        public void ThenPetShouldBeInResults(string petName)
        {
            var pet = _scenarioContext[$"Pet_{petName}"] as Pet;
            _petList!.Should().Contain(p => p.Id == pet!.Id);
        }

        [Then(@"the pet should be created successfully")]
        public void ThenPetShouldBeCreatedSuccessfully()
        {
            _currentPet.Should().NotBeNull();
            _currentPet!.Id.Should().BeGreaterThan(0);
        }

        [Then(@"I should receive inventory counts by status")]
        public void ThenIShouldReceiveInventory()
        {
            _inventory.Should().NotBeNull();
            _inventory!.Should().NotBeEmpty();
            _inventory.Should().ContainKey("available");
        }

        [Then(@"the order should be created successfully")]
        public void ThenOrderShouldBeCreated()
        {
            _currentOrder.Should().NotBeNull();
            _currentOrder!.Id.Should().BeGreaterThan(0);
        }

        [Then(@"the order quantity should be (.*)")]
        public void ThenOrderQuantityShouldBe(int expectedQuantity)
        {
            _currentOrder!.Quantity.Should().Be(expectedQuantity);
        }

        [Then(@"the order status should be ""(.*)""")]
        public void ThenOrderStatusShouldBe(string expectedStatus)
        {
            _currentOrder!.Status.Should().Be(expectedStatus);
        }

        [Then(@"the order should contain correct details")]
        public void ThenOrderShouldContainCorrectDetails()
        {
            _currentOrder.Should().NotBeNull();
            _currentOrder!.Id.Should().BeGreaterThan(0);
            _currentOrder.PetId.Should().BeGreaterThan(0);
        }

        [Then(@"the order should belong to pet ""(.*)""")]
        public void ThenOrderShouldBelongToPet(string petName)
        {
            var pet = _scenarioContext[$"Pet_{petName}"] as Pet;
            _currentOrder!.PetId.Should().Be(pet!.Id);
        }

        [Then(@"the order should be in ""(.*)"" status")]
        public void ThenOrderShouldBeInStatus(string status)
        {
            _currentOrder!.Status.Should().Be(status);
        }

        [Then(@"the user username should be ""(.*)""")]
        public void ThenUserUsernameShouldBe(string expectedUsername)
        {
            _currentUser!.Username.Should().Be(expectedUsername);
        }

        [Then(@"I should receive a session token")]
        public void ThenIShouldReceiveSessionToken()
        {
            _sessionToken.Should().NotBeNullOrEmpty();
        }

        #endregion
    }
}
