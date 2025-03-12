using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace VuqarDoctorBackend.Models.DTOs.Treatment
{
	public class TreatmentRequestConverter : JsonConverter<CreateTreatmentRequest>
	{
		public override CreateTreatmentRequest Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			var jsonDoc = JsonDocument.ParseValue(ref reader);
			var root = jsonDoc.RootElement;

			var request = new CreateTreatmentRequest()
			{
				Organs = new Dictionary<string, bool>()
			};

			foreach (var property in root.EnumerateObject())
			{
				if (property.Name.StartsWith("x") && int.TryParse(property.Name.Substring(1), out _))
				{
					request.Organs[property.Name] = property.Value.GetBoolean();
				}
				else
				{
					var propInfo = typeof(CreateTreatmentRequest).GetProperty(property.Name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
					if (propInfo != null && propInfo.CanWrite)
					{
						var value = JsonSerializer.Deserialize(property.Value.GetRawText(), propInfo.PropertyType, options);
						propInfo.SetValue(request, value);
					}
				}
			}

			return request;
		}

		public override void Write(Utf8JsonWriter writer, CreateTreatmentRequest value, JsonSerializerOptions options)
		{
			JsonSerializer.Serialize(writer, value, options);
		}
	}
}
