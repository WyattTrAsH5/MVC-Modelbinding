namespace MVC_Modelbinding.Models
{
    public class RescueDog
    {
        /// <summary>
        /// Unique ID for the dog
        /// </summary>
        public int DogId { get; set; }

        /// <summary>
        /// Name of the rescue dog
        /// </summary>
        public required string DogName { get; set; }

        /// <summary>
        /// Breed of the rescue dog
        /// </summary>
        public required string DogBreed { get; set; }

        /// <summary>
        /// Age of the rescue dog
        /// </summary>
        public int DogAge { get; set; }

        /// <summary>
        /// Indicates if the dog has an adoption application
        /// </summary>
        public bool HasApplication { get; set; }
    }
}
