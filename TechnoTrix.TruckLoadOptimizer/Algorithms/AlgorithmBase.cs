using TechnoTrix.ContainerPacking.Entities;
using System.Collections.Generic;

namespace TechnoTrix.ContainerPacking.Algorithms
{
	public abstract class AlgorithmBase
	{
		public abstract ContainerPackingResult Run(Container container, List<Item> items);
	}
}