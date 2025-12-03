using AuthWeb.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;

namespace AuthWeb.Services
{
    // 2. TempData için kullanacağımız Extension metodlarını oluşturalım
    public static class TempDataExtensions
    {
        private const string ToastMessagesKey = "ToastMessages";

        public static void AddToastMessage(this ITempDataDictionary tempData, string message, string type = "Bilgi")
        {
            var messages = tempData.GetToastMessages() ?? [];
            messages.Add(new ToastMessage { Text = message, Type = type });
            tempData[ToastMessagesKey] = JsonConvert.SerializeObject(messages);
        }

        public static void AddSuccessMessage(this ITempDataDictionary tempData, string message)
        {
            tempData.AddToastMessage(message, "Başarılı");
        }

        public static void AddErrorMessage(this ITempDataDictionary tempData, string message)
        {
            tempData.AddToastMessage(message, "Hata");
        }

        public static void AddWarningMessage(this ITempDataDictionary tempData, string message)
        {
            tempData.AddToastMessage(message, "Uyarı");
        }

        public static List<ToastMessage> GetToastMessages(this ITempDataDictionary tempData)
        {
            if (!tempData.TryGetValue(ToastMessagesKey, out object? value))
                return [];

            var serializedData = value as string;
            tempData.Keep(ToastMessagesKey); // Önemli: TempData'yı okuduktan sonra koruyoruz

            if (string.IsNullOrEmpty(serializedData))
                return [];

            return JsonConvert.DeserializeObject<List<ToastMessage>>(serializedData) ?? [];
        }

        public static void ClearToastMessages(this ITempDataDictionary tempData)
        {
            tempData.Remove(ToastMessagesKey);
        }
    }
}