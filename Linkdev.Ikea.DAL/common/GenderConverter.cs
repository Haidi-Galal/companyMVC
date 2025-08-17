using Linkdev.Ikea.DAL.common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.common
{
    internal class GenderConverter : JsonConverter<Gender>
    {
        public override Gender Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string gender = reader.GetString() ?? "";
            var gendertype = gender.ToLower() switch
            {
                "male" => Gender.male,        // Match your lowercase enum values
                "female" => Gender.female,    // Match your lowercase enum values
                _ => Gender.male              // Default fallback
            };
            return gendertype;
        }

        public override void Write(Utf8JsonWriter writer, Gender value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
