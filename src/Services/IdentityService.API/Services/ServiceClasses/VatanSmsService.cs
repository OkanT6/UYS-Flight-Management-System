using System.Text;
using System.Text.Json;
using IdentityService.API.Services.Interfaces;

namespace IdentityService.API.Services.ServiceClasses;

public class VatanSmsService : ISmsService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<VatanSmsService> _logger;

    public VatanSmsService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<VatanSmsService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<SmsResult> SendOtpAsync(string phoneNumber, string otpCode)
    {
        try
        {
            var apiId = _configuration["VatanSms:ApiId"];
            var apiKey = _configuration["VatanSms:ApiKey"];
            var sender = _configuration["VatanSms:Sender"];

            // Telefon numarasını formatla (başında 0 varsa kaldır)
            var formattedPhone = phoneNumber.TrimStart('0');
            if (!formattedPhone.StartsWith("90"))
            {
                formattedPhone = "90" + formattedPhone;
            }

            var requestBody = new
            {
                api_id = apiId,
                api_key = apiKey,
                sender = sender,
                message_type = "turkce",
                message = $"UYS dogrulama kodunuz: {otpCode}. Bu kod 5 dakika gecerlidir.",
                phones = new[] { formattedPhone }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                "https://api.vatansms.net/api/v1/otp",
                content);

            var responseBody = await response.Content.ReadAsStringAsync();

            _logger.LogInformation(
                "VatanSMS Response: {StatusCode} - {Body}",
                response.StatusCode,
                responseBody);

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<VatanSmsResponse>(responseBody);

                if (result?.status == "success")
                {
                    return new SmsResult(true, result.message_id, null);
                }

                return new SmsResult(false, null, result?.message ?? "Bilinmeyen hata");
            }

            return new SmsResult(false, null, $"HTTP {response.StatusCode}: {responseBody}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMS gönderme hatası: {Phone}", phoneNumber);
            return new SmsResult(false, null, ex.Message);
        }
    }

    private class VatanSmsResponse
    {
        public string? status { get; set; }
        public string? message { get; set; }
        public string? message_id { get; set; }
    }
}