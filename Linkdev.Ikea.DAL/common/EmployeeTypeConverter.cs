using Linkdev.Ikea.DAL.common.Entities;
using Linkdev.Ikea.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.common
{
    internal class EmployeeTypeConverter : JsonConverter<EmployeeType>
    {
        public override EmployeeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string employeeType = reader.GetString() ?? "";
            var empType = employeeType.ToLower() switch
            {
                "fulltime" => EmployeeType.fulltime,    // Match your lowercase enum values
                "parttime" => EmployeeType.parttime,    // Match your lowercase enum values
                "intern" => EmployeeType.intern,        // Match your lowercase enum values
                _ => EmployeeType.fulltime              // Default fallback
            };
            return empType;
        }

        public override void Write(Utf8JsonWriter writer, EmployeeType value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
