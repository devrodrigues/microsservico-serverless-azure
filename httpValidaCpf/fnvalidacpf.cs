using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Linq;

namespace httpValidaCpf
{
    public static class FnValidaCpf
    {
        [FunctionName("fnvalidacpf")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Iniciando a validação do CPF.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);

            if (data == null)
            {
                return new BadRequestObjectResult("Por favor, informe o CPF.");
            }

            string cpf = data?.cpf != null ? data.cpf.ToString() : null;

            if (string.IsNullOrWhiteSpace(cpf))
            {
                return new BadRequestObjectResult("Por favor, informe o CPF.");
            }

            bool valido = ValidaCPF(cpf);
            var responseMessage = new { cpf = cpf, valido = valido };

            log.LogInformation($"CPF: {cpf} - Válido: {valido}");

            return new OkObjectResult(responseMessage);
        }

        public static bool ValidaCPF(string cpf)
        {
            if (string.IsNullOrEmpty(cpf))
                return false;

            // Remove quaisquer caracteres não numéricos
            var digits = new string(cpf.Where(char.IsDigit).ToArray());

            if (digits.Length != 11)
                return false;

            // Rejeita sequência com todos os dígitos iguais, exceto a sequência de zeros
            bool allEqual = digits.All(c => c == digits[0]);
            if (allEqual && digits[0] != '0')
                return false;

            int[] num = digits.Select(c => c - '0').ToArray();

            // Cálculo do primeiro dígito verificador
            int sum = 0;
            for (int i = 0; i < 9; i++)
                sum += num[i] * (10 - i);

            int remainder = sum % 11;
            int d1 = (remainder < 2) ? 0 : 11 - remainder;

            if (num[9] != d1)
                return false;

            // Cálculo do segundo dígito verificador
            sum = 0;
            for (int i = 0; i < 10; i++)
                sum += num[i] * (11 - i);

            remainder = sum % 11;
            int d2 = (remainder < 2) ? 0 : 11 - remainder;

            return num[10] == d2;
        }
    }
}
