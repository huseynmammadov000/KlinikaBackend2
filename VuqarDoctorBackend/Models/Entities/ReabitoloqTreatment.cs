namespace VuqarDoctorBackend.Models.Entities
{
	public class ReabitoloqTreatment
	{
		public int ReabitoloqId { get; set; }
		public Reabitoloq Reabitoloq { get; set; } = null!;

		public int TreatmentId { get; set; }
		public Treatment Treatment { get; set; } = null!;
	}
}
