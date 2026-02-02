using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ClaykhoeEnt.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace ClaykhoeEnt.Pages
{
    public partial class Contact
    {
        private ClaykhoeEnt.Models.Contact contact = new();
        private EditContext editContext;

        #region Init
        protected override void OnInitialized()
        {
            editContext = new EditContext(contact);
        }

        // Method to call from parent component to show the modal
        public async Task Show(string modalType)
        {
            if(modalType == "success")
            {
                await js.InvokeAsync<string>("showModal", "SuccessModal");
            }
            else if(modalType == "error")
            {
                await js.InvokeAsync<string>("showModal", "ErrorModal");
            }
        }

        // Method to call from parent component or internal button to hide the modal
        public async Task Hide(string modalType)
        {
            if(modalType == "success")
            {
                await js.InvokeAsync<string>("closeModal", "SuccessModal");
            }
            else if(modalType == "error")
            {
                await js.InvokeAsync<string>("closeModal", "ErrorModal");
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

        protected async Task SendMessage()
        {
            string jsonSerialized = JsonSerializer.Serialize(contact);
            StringContent content = new (jsonSerialized, Encoding.UTF8,"application/json");

            try
            {
                HttpResponseMessage response = await client.PostAsync(requestUri: "/api/send-email", content: content);
                if(response.IsSuccessStatusCode)
                {
                    ClaykhoeEnt.Models.Contact result = await response.Content.ReadFromJsonAsync<ClaykhoeEnt.Models.Contact>();
                    await ShowCloseSuccess();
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
            contact = new();
            StateHasChanged();
        }
    }
}