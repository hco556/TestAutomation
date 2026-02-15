using Core.API;
using Core.Constants;
using Core.Utilities;
using Microsoft.Playwright;
using ApiServices.DTOs.Petstore;


namespace ApiServices.Services
{
    public class PetstorePetServices : BaseApiService
    {
        public PetstorePetServices(string? baseUrl = null) : base(baseUrl)
        {
        }

        public async Task<Pet> AddPetAsync(Pet pet)
        {
            LogRequest("POST", PetstoreEndpoints.Pet.Create);

            var options = new RequestBuilder()
                .WithJsonBody(pet)
                .Build();

            var response = await ApiClient.PostAsync(PetstoreEndpoints.Pet.Create, options);

            var createdPet = await DeserializeResponseAsync<Pet>(response, "AddPet");
            Logger.Info($"Pet created successfully: {createdPet.Name} (ID: {createdPet.Id})");

            return createdPet;
        }

        public async Task<Pet> UpdatePetAsync(Pet pet)
        {
            LogRequest("POST", PetstoreEndpoints.Pet.Update);

            var options = new RequestBuilder().WithJsonBody(pet).Build();

            var response = await ApiClient.PostAsync(PetstoreEndpoints.Pet.Update, options);

            var updatedPet = await DeserializeResponseAsync<Pet>(response, "UpdatePet");

            Logger.Info($"Pet updated successfully: {updatedPet.Name} (ID: {updatedPet.Id})");

            return updatedPet;
        }

        public async Task<Pet> GetPetByIdAsync(long petId)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.Pet.GetById, petId);
            LogRequest("GET", endpoint);

            var options = new RequestBuilder().Build();
            var response = await ApiClient.GetAsync(endpoint, options);

            var pet = await DeserializeResponseAsync<Pet>(response, "GetPetById");
            Logger.Info($"Pet retrieved: {pet.Name} (ID: {pet.Id})");

            return pet;
        }

        public async Task<List<Pet>> FindPetsByStatusesAsync(PetStatus status)
        {
            LogRequest("GET", PetstoreEndpoints.Pet.FindByStatus);
            var options = new RequestBuilder()
                .AddQueryParameter("status", status.ToString().ToLower())
                .Build();

            var response = await ApiClient.GetAsync(PetstoreEndpoints.Pet.FindByStatus, options);
            var pets = await DeserializeResponseAsync<List<Pet>>(response, "FindPetByStatus");
            Logger.Info($"Found {pets.Count} pets with status: {status}");

            return pets;
        }

        public async Task<ApiResponse> DeletePetAsync(long petId)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.Pet.DeleteById, petId);
            LogRequest("DELETE", endpoint);

            var options = GetAuthenticatedRequestBuilder().Build();

            var response = await ApiClient.DeleteAsync(endpoint, options);
            await ValidateAndReturnResponseAsync(response, "DeletePet");

            Logger.Info($"Pet deleted successfully (ID: {petId})");

            return new ApiResponse
            {
                Code = LastStatusCode,
                Type = "success",
                Message = $"Pet with ID {petId} deleted successfully."
            };
        }

        public async Task<ApiResponse> UploadPetImageAsync(string petId, string imagePath, string? additionalMetadata = null)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.Pet.UploadImage, petId);
            LogRequest("POST", endpoint);

            var options = new RequestBuilder()
                 .WithMultipartData(form =>
                 {
                     form.Set("file", new FilePayload
                     {
                         Name = Path.GetFileName(imagePath),
                         MimeType = "image/jpeg",
                         Buffer = File.ReadAllBytes(imagePath)
                     });
                     if (!string.IsNullOrEmpty(additionalMetadata))
                     {
                         form.Set("additionalMetadata", additionalMetadata);
                     }
                 })
                 .Build();

            var response = await ApiClient.PostAsync(endpoint, options);

            var result = await DeserializeResponseAsync<ApiResponse>(response, "UploadImage");
            Logger.Info($"Image uploaded for pet {petId}");

            return result;
        }
    }
}
