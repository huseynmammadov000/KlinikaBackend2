using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace VuqarDoctorBackend.Models.DTOs.Treatment;


	public class UpdateTreatmentRequestConverter : JsonConverter<UpdateTreatmentRequest>
	{
		public override UpdateTreatmentRequest Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			var jsonDoc = JsonDocument.ParseValue(ref reader);
			var root = jsonDoc.RootElement;

			var request = new UpdateTreatmentRequest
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
					var propInfo = typeof(UpdateTreatmentRequest).GetProperty(property.Name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
					if (propInfo != null && propInfo.CanWrite)
					{
						var value = JsonSerializer.Deserialize(property.Value.GetRawText(), propInfo.PropertyType, options);
						propInfo.SetValue(request, value);
					}
				}
			}

			return request;
		}

		public override void Write(Utf8JsonWriter writer, UpdateTreatmentRequest value, JsonSerializerOptions options)
		{
			JsonSerializer.Serialize(writer, value, options);
		}
	}

