using System;
using System.Collections.Generic;

namespace Review
{
    internal class PickupHistory
    {
        const int maxCount = 10;
        List<string> records = new List<string>(maxCount);
        int latestIndex = -1;
        public void AddRecord(string itemName)
        {
            latestIndex = (latestIndex + 1) % maxCount;
            if (records.Count < maxCount)
            {
                records.Add(itemName);
            }
            else
            {
                records[latestIndex] = itemName;
            }
            
        }
        public void ShowHistory()
        {
            if(records.Count == 0)
            {
                Console.WriteLine("未查询到有效记录");
            }
            else
            {
                for (int i = (latestIndex - (records.Count - 1) + maxCount) % maxCount, j = 0; 
                    j < records.Count; i = (i + 1) % maxCount, j++)
                {
                    Console.WriteLine(records[i]);
                }
            }
        }
    }
}
