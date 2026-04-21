using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NutritionPlan
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Calculator Plan Alimentar ===");
            Console.WriteLine();

            // Colectare date de la utilizator
            Console.Write("Inaltime (cm): ");
            double height = double.Parse(Console.ReadLine());

            Console.Write("Greutate (kg): ");
            double weight = double.Parse(Console.ReadLine());

            Console.Write("Varsta (ani): ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Sex (M/F): ");
            string gender = Console.ReadLine().Trim().ToUpper();

            Console.WriteLine("Nivel activitate fizica:");
            Console.WriteLine("1. Sedentar (fara exercitii sau job de birou)");
            Console.WriteLine("2. Moderat (exercitii usoare 1-3 zile/saptamana)");
            Console.WriteLine("3. Intens (exercitii moderate 3-5 zile/saptamana)");
            Console.Write("Alegeti (1/2/3): ");
            int activityChoice = int.Parse(Console.ReadLine());

            // Calcul BMR folosind formula Mifflin-St Jeor
            double bmr = CalculateBMR(height, weight, age, gender);

            // Determinare factor activitate
            double activityMultiplier = GetActivityMultiplier(activityChoice);

            // Calcul TDEE (Total Daily Energy Expenditure)
            double tdee = bmr * activityMultiplier;

            // Calcul deficit caloric (deficit de 500 calorii pentru pierdere in greutate)
            double calorieDeficit = tdee - 500;

            Console.WriteLine();
            Console.WriteLine("=== Rezultate ===");
            Console.WriteLine($"BMR (Metabolism bazal): {bmr:F0} calorii/zi");
            Console.WriteLine($"TDEE (Necesar zilnic total): {tdee:F0} calorii/zi");
            Console.WriteLine($"Necesar caloric pentru deficit: {calorieDeficit:F0} calorii/zi");
            Console.WriteLine();

            // Solicitare cheie OpenAI
            Console.Write("Doriti sa generati un plan alimentar cu OpenAI? Introduceti cheia API (sau apasati Enter pentru a sari): ");
            string apiKey = Console.ReadLine().Trim();

            if (!string.IsNullOrEmpty(apiKey))
            {
                try
                {
                    Console.WriteLine("Se genereaza planul alimentar...");
                    var mealPlan = GenerateMealPlanAsync(apiKey, height, weight, age, gender, activityChoice, calorieDeficit).Result;
                    Console.WriteLine();
                    Console.WriteLine("=== Plan Alimentar Sugerat ===");
                    Console.WriteLine(mealPlan);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Eroare la generarea planului alimentar: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Ati sarit peste generarea planului alimentar.");
            }

            Console.WriteLine();
            Console.WriteLine("Apasati orice tasta pentru a iesi...");
            Console.ReadKey();
        }

        static double CalculateBMR(double height, double weight, int age, string gender)
        {
            // Formula Mifflin-St Jeor
            if (gender == "M")
            {
                return (10 * weight) + (6.25 * height) - (5 * age) + 5;
            }
            else if (gender == "F")
            {
                return (10 * weight) + (6.25 * height) - (5 * age) - 161;
            }
            else
            {
                throw new ArgumentException("Sexul trebuie sa fie M sau F");
            }
        }

        static double GetActivityMultiplier(int activityChoice)
        {
            switch (activityChoice)
            {
                case 1: // Sedentar
                    return 1.2;
                case 2: // Moderat
                    return 1.55;
                case 3: // Intens
                    return 1.725;
                default:
                    return 1.2;
            }
        }

        static async Task<string> GenerateMealPlanAsync(string apiKey, double height, double weight, int age, string gender, int activityChoice, double calorieTarget)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
                httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                string genderText = gender == "M" ? "masculin" : "feminin";
                string activityText = activityChoice == 1 ? "sedentar" : (activityChoice == 2 ? "moderat" : "intens");

                var prompt = $@"Genereaza un plan alimentar detaliat pentru o persoana cu urmatoarele caracteristici:
- Inaltime: {height} cm
- Greutate: {weight} kg
- Varsta: {age} ani
- Sex: {genderText}
- Nivel activitate: {activityText}
- Necesar caloric pentru deficit: {calorieTarget:F0} calorii/zi

Planul trebuie sa includa:
1. Mic dejun
2. Pranz
3. Cina
4. 2 gustari

Pentru fiecare masa, specifica:
- Numele preparatului
- Ingredientele principale
- Aproximativul de calorii

Fa recomandari sanatoase si echilibrate din punct de vedere nutritional.";

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = prompt
                        }
                    },
                    max_tokens = 1000,
                    temperature = 0.7
                };

                var jsonRequest = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync("chat/completions", content);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                var jsonResponse = JObject.Parse(responseBody);

                return jsonResponse["choices"][0]["message"]["content"].ToString();
            }
        }
    }
}
