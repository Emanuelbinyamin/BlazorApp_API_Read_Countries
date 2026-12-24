 namespace BlazorApp_API_Read_Countries.Model
    {
        public class CountryGame
        {
            private List<Country> allCountries; // List to hold all available countries
            private List<Country> selectedCountries; // List to hold selected countries
            private Random random; // Random number generator

            // Constructor to initialize the game with a list of countries
            public CountryGame(List<Country> countries)
            {
                allCountries = new List<Country>(countries); // Initialize allCountries with the provided list
                selectedCountries = new List<Country>(); // Initialize selectedCountries
                random = new Random(); // Initialize random number generator
            }

            // Method to start the game
            public void StartGame()
            {
                ShuffleCountries(); // Shuffle the list of countries
                SelectInitialCountries(); // Select the initial 7 countries
            }

            // Method to shuffle the list of countries
            private void ShuffleCountries()
            {
                int n = allCountries.Count; // Get the number of countries
                while (n > 1) // Loop through the list
                {
                    n--; // Decrement the counter
                    int k = random.Next(n + 1); // Generate a random index
                    Country value = allCountries[k]; // Get the country at index k
                    allCountries[k] = allCountries[n]; // Swap the values at indices k and n
                    allCountries[n] = value; // Assign the swapped value to index n
                }
            }

            // Method to select the initial 7 countries
            private void SelectInitialCountries()
            {
                selectedCountries.Clear(); // Clear the list of selected countries
                for (int i = 0; i < 7; i++) // Loop 7 times to select 7 countries
                {
                    selectedCountries.Add(allCountries[i]); // Add the country at index i to the selected countries list
                }
                // Optionally, you can remove the selected countries from the allCountries list to prevent repeats.
                foreach (Country country in selectedCountries) // Loop through selected countries
                {
                    allCountries.Remove(country); // Remove each selected country from allCountries
                }
            }

            // Method to get the next country
            public Country GetNextCountry()
            {
                if (allCountries.Count == 0) // If all countries have been selected
                {
                    // Reshuffle the list and start again
                    ShuffleCountries();
                    allCountries.AddRange(selectedCountries);
                    SelectInitialCountries();
                }
                int index = random.Next(allCountries.Count); // Generate a random index
                Country nextCountry = allCountries[index]; // Get the country at the generated index
                allCountries.RemoveAt(index); // Remove the country from the list of available countries
                return nextCountry; // Return the next country
            }
        }

    }


