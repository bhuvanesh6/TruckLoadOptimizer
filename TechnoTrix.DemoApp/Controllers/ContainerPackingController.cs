using System.Collections.Generic;
using TechnoTrix.ContainerPacking;
using TechnoTrix.ContainerPacking.Entities;
using TechnoTrix.DemoApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.EntityFrameworkCore.Internal;

namespace TechnoTrix.DemoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContainerPackingController : ControllerBase
    {
        // POST api/values
        [HttpPost]
        public ActionResult<List<ContainerPackingResult>> Post([FromBody] ContainerPackingRequest request)
        {
            request.AlgorithmTypeIDs = new List<int> { 1 };
            //return PackingService.Pack(request.Containers, request.ItemsToPack, request.AlgorithmTypeIDs);

            List<ContainerPackingResult> package = new List<ContainerPackingResult>();
            List<ContainerPackingResult> restult = new List<ContainerPackingResult>();

            List<Container> lstContainers = new List<Container>();
            //lstContainers = request.Containers;
            List<Item> lstItems = new List<Item>();
            lstItems = request.ItemsToPack;


            ////test data
            //lstItems.Add(new Item(1, 5, 5, 5, 3, "G1"));
            //lstItems.Add(new Item(2, 2, 2, 2, 2, "G2"));
            //lstItems.Add(new Item(3, 5, 5, 5, 2, "G1"));
            //request.Containers.Add(new Container(1, 30, 30, 30));



            int containerId = 0;
            //containerId++;
            int unpackedItemsCount;
            int packedItemsCount;
            int TotalUnpackedItems = 0;
            int TotalPackedItems = 0;
            double TotalWeightage = 0;

            Container container = new Container(containerId, 10, 10, 10, 1000);
            int totalPackages = 0;
            foreach (var items in lstItems)
            {
                totalPackages += items.Quantity;
            }

            //for (int i = 0; i < totalPackages; i++)
            //{
            //    lstContainers.Add(new Container(containerId, 10, 10, 10));
            //    containerId++;

            //}

            ////request.Containers = lstContainers;
            ////request.ItemsToPack = lstItems;
            ///


            //Assign lstItems from input to tempItemList as lstItemswill get updated during manipulation
            var inputItemList = lstItems;

            //Identify Different or Unique Groups

            var uniqueGroups = inputItemList.Select(x => x.Group).Distinct();

            //lstContainers.Clear();
            //unpackedItemsCount = 0;
            //packedItemsCount = 0;

            //foreach (var group in uniqueGroups)
            //{

            //lstItems = inputItemList.Select(x => x).Where(x => x.Group.Equals(group)).ToList();

            //lstItems = inputItemList.GroupBy(x => x.Group).ToList<Item>();


            var queryGroupedItems =
        from item in inputItemList
        group item by item.Group into newGroup
        orderby newGroup.Key
        select newGroup;

            List<Item> newGroupedItems = new List<Item>();
            int ItemId = 0;
            foreach (var group in queryGroupedItems)
            {
                ItemId++;
                foreach (var items in group)
                {
                    for (int i = 0; i < items.Quantity; i++)
                    {
                        newGroupedItems.Add(new Item(ItemId, items.Dim1, items.Dim2, items.Dim3, 1, group.Key,items.Weightage));
                    }
                }
            }

            lstItems = newGroupedItems;

            if (lstItems.Count > 0)
            {
                do
                {
                    lstContainers.Clear();
                    ////lstContainers.Add(new Container(containerId, 10, 10, 10,1000));
                    if (request.Containers.Count > containerId)
                        lstContainers.Add(request.Containers[containerId]);

                    containerId++;

                    unpackedItemsCount = 0;
                    packedItemsCount = 0;


                    package = PackingService.Pack(lstContainers, lstItems, request.AlgorithmTypeIDs);

                    if (package.Count > 0)
                    {
                        if (package[0].AlgorithmPackingResults.Count > 0 && package[0].AlgorithmPackingResults[0].UnpackedItems != null)
                        {
                            lstItems = package[0].AlgorithmPackingResults[0].UnpackedItems;
                            unpackedItemsCount = package[0].AlgorithmPackingResults[0].UnpackedItems.Count;
                            TotalUnpackedItems = unpackedItemsCount;

                            package[0].AlgorithmPackingResults[0].TotalUnpackedItems = TotalUnpackedItems;
                            packedItemsCount = package[0].AlgorithmPackingResults[0].PackedItems.Count;
                            TotalPackedItems += packedItemsCount;
                            package[0].AlgorithmPackingResults[0].TotalPackedItems = TotalPackedItems;
                            TotalWeightage += package[0].AlgorithmPackingResults[0].TotalWeightage;
                        }
                        restult.Add(package[0]);

                    }
                }
                while (unpackedItemsCount != 0);
            }


            //}

            //restult1 = PackingService.Pack(request.Containers, request.ItemsToPack, request.AlgorithmTypeIDs);
            //restult2 = PackingService.Pack(lstContainers, request.ItemsToPack, request.AlgorithmTypeIDs);

            //restult.Add(restult1[0]);
            //restult.Add(restult2[0]);

            return restult;

        }
    }
}