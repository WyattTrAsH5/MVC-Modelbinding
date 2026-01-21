using System.ComponentModel.DataAnnotations;

namespace MVC_Modelbinding.Models

/// <summary>
/// Database implementation would be added here
///</summary>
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
        [StringLength(20)]
        [Required(ErrorMessage = "Dog name is required")]
        public required string DogName { get; set; }

        /// <summary>
        /// Breed of the rescue dog
        /// </summary>
        public required string DogBreed { get; set; }

        /// <summary>
        /// Age of the rescue dog
        /// </summary>
        [Range(0, 25, ErrorMessage = "Age must be between 0 and 25")]
        public int DogAge { get; set; }

        /// <summary>
        /// Indicates if the dog has an adoption application
        /// </summary>
        public bool HasApplication { get; set; }
    }
}
