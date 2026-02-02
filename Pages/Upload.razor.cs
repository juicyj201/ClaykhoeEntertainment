using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using ClaykhoeEnt.Services;
using Microsoft.JSInterop;

namespace ClaykhoeEnt.Pages
{
    public partial class Upload
    {
        private ClaykhoeEnt.Models.File file = new();
        private IBrowserFile video = null;
        private EditContext editContext;
        private ElementReference fileInput;
        private bool IsUserAuthenticated = false;
        private string name = null;
        private string pass = null;

        #region Init
        protected override async Task OnInitializedAsync()
        {
            editContext = new EditContext(file);            
             
            if (!(await IsAuthenticated()))
            {
                await GotoLogin();
            }
        }

        // Method to call from parent component to show the modal
        public async Task Show(string modalType)
        {
            if(modalType == "success")
            {
                await js.InvokeAsync<string>("showModal", "UploadSuccessModal");
            }
            else if(modalType == "error") 
            {
                await js.InvokeAsync<string>("showModal", "UploadErrorModal");
            }
        }

        // Method to call from parent component or internal button to hide the modal
        public async Task Hide(string modalType)
        {
            if(modalType == "success")
            {
                await js.InvokeAsync<string>("closeModal", "UploadSuccessModal");
            }
            else if(modalType == "error")
            {
                await js.InvokeAsync<string>("closeModal", "UploadErrorModal");
            }
        }

        public async Task ShowCloseSuccess(){
            await Show("success").WaitAsync(TimeSpan.FromSeconds(5));
            await Hide("success");
            Clear();
        }

        public async Task ShowCloseError(){
            await Show("error").WaitAsync(TimeSpan.FromSeconds(5));
            await Hide("error");
        }
        #endregion

        protected async Task OnVideoChange(InputFileChangeEventArgs e)
        {  
            video = e.File;
            StateHasChanged();
        }

        protected async Task UploadVideo()
        {
            try
            {
                string jsonSerialized = JsonSerializer.Serialize(file);
                StringContent content = new (jsonSerialized, Encoding.UTF8,"application/json");
                HttpResponseMessage response = await client.PostAsync(requestUri: "/api/video-upload-notification", content: content);

                if(response.IsSuccessStatusCode)
                {
                    ClaykhoeEnt.Models.File returnedFile = await response.Content.ReadFromJsonAsync<ClaykhoeEnt.Models.File>();
                    if(returnedFile != null && !string.IsNullOrEmpty(returnedFile.Title))
                    {
                        var uploadResponse = await service.UploadFileAsync(video);
                
                        if(uploadResponse._Success)
                        {
                            //Console.WriteLine("Video upload was successful");
                            await ShowCloseSuccess();
                        }
                        else throw new Exception(uploadResponse._Error);
                    }
                     else throw new Exception(response.ReasonPhrase);
                }
                else throw new Exception(response.ReasonPhrase);
            }
            catch(Exception e)
            {
                //Console.WriteLine(e.Message);
                await ShowCloseSuccess();
            }
        }

        protected void Clear()
        {
            file = new();
            video = null;
            StateHasChanged();
        }

        private async Task<bool> IsAuthenticated()
        {
            if(string.IsNullOrEmpty(await tokenStorage.GetValidTokenAsync())) return false;
            else return true;
        }

        private async Task GotoLogin()
        {
            if(await Auth.Login(name, pass, tokenStorage))
            {
                await tokenStorage.SaveTokensAsync(Auth.GetToken());
                IsUserAuthenticated = true;
            }
        }

        private async Task GetData()
        {
            var request = Auth.CreateRequest(HttpMethod.Get, "/api/protected");
            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                if(string.IsNullOrEmpty(await tokenStorage.GetValidTokenAsync())) await tokenStorage.SaveTokensAsync(data);
            }
        }
    }
}