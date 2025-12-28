using TechnoTrix.ContainerPacking.Entities;
using System.Collections.Generic;

namespace TechnoTrix.DemoApp.Models
{
	public class ContainerPackingRequest
	{
		public List<Container> Containers { get; set; }

		public List<Item> ItemsToPack { get; set; }

		public List<int> AlgorithmTypeIDs { get; set; }
	}
}