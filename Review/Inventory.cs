using System;
using System.Collections.Generic;

namespace Review
{
    internal class Inventory
    {
        const int bagCapacity = 2;
        const int defaultStackSize = 3;
        const int shieldPotionStackSize = 1;
        readonly Dictionary<string, int> bag = new Dictionary<string, int>();

        private int GetMaxStackSize(string itemName)
        {
            switch (itemName)
            {
                case "护盾药剂":
                    return shieldPotionStackSize;
                default:
                    return defaultStackSize;
            }

        }
        public bool TryAdd(string itemName)
        {
            int itemStakeSize = GetMaxStackSize(itemName);
            //判断背包中是否存在已有同类物品
            if (bag.ContainsKey(itemName))
            {
                if(bag[itemName] < itemStakeSize)
                {
                    bag[itemName] += 1;
                    return true;
                }
                return false;
            }
            else
            {
                if(bag.Count < bagCapacity)
                {
                    bag.Add(itemName, 1);
                    return true;
                }
                return false;
            }
        }

        public bool TryRemove(string itemName)
        {
            if (bag.ContainsKey(itemName))//背包中是否有该类道具
            {
                bag[itemName] -= 1;
                if (bag[itemName] == 0)
                {
                    bag.Remove(itemName);
                    
                }
                return true;
            }
            return false;
        }

        public int GetCount(string itemName)
        {
            int itemCount;
            bag.TryGetValue(itemName, out itemCount);
            return itemCount;
        }
    }
}
