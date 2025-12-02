using System;
using System.Text.Json.Serialization;

namespace UserManagementAPI.Models
{
    public class User
    {
        [JsonInclude]
        [JsonPropertyName("_id")]
        private Guid? _id = null;
        [JsonInclude]
        [JsonPropertyName("_createdAt")]
        private DateTime? _createdAt = null;

        
        public Guid Id { 
            get{
                if(this._id.HasValue == false){
                    this._id = Guid.NewGuid();
                }
                return _id.Value!;
            }
            //init=> this._id = value;
        } 
        public DateTime CreatedAt {
            get{
                if(this._createdAt.HasValue == false){
                    this._createdAt = DateTime.UtcNow;
                }
                return _createdAt.Value!;
            }
            //init=> this._createdAt = value;
        } 

        public required string FirstName { get; set; } = string.Empty;
        public required string LastName { get; set; } = string.Empty;
        public required string Email { get; set; } = string.Empty;
        
        public override string ToString()
        {
            return $"User(Id={Id}, CreatedAt={CreatedAt}, FirstName={FirstName}, LastName={LastName}, Email={Email})";
        }

    }

    
}
