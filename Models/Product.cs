using System.ComponentModel.DataAnnotations;

namespace WireframeApi.Models
{
    /// <summary>
    /// Represents a product entity in the system.
    /// Contains basic details such as name and price.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Gets or sets the unique identifier for the product.
        /// </summary>
        public int Id { get; set; }  // Primary key

        /// <summary>
        /// Gets or sets the name of the product.
        /// Required and limited to a maximum of 100 characters.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the price of the product.
        /// Must be between 0.01 and 999999.99 to ensure valid pricing and fit within database precision limits.
        /// </summary>
        [Range(0.01, 999999.99)]
        public decimal Price { get; set; }
    }
}