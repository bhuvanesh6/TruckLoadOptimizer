using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnoTrix.ContainerPacking.Utilities;
using System.IO;

namespace TechnoTrix.ContainerPacking.Entities
{
	/// <summary>
	/// The container packing result.
	/// </summary>
	[DataContract]
	public class ContainerPackingResult
	{
		#region Constructors

		public ContainerPackingResult()
		{
			File.AppendAllText(@"c:\Truck_Load_Optimizer\ActivityTracker.txt", "\n" + Convert.ToString(ExcelUtlity.activityTrackerId++) + "\n public ContainerPackingResult() \n\n");

			this.AlgorithmPackingResults = new List<AlgorithmPackingResult>();
		}

		#endregion Constructors

		#region Public Properties

		/// <summary>
		/// Gets or sets the container ID.
		/// </summary>
		/// <value>
		/// The container ID.
		/// </value>
		[DataMember]
		public int ContainerID { get; set; }

		[DataMember]
		public List<AlgorithmPackingResult> AlgorithmPackingResults { get; set; }

		#endregion Public Properties
	}
}