//Top K Frequent Elements
// Leetcode 347 (Hash, and Hashset)

// it can be solved by piriory queue

public class TopFrequentElements
{
    public int[] TopKFrequent(int[] nums, int k)
    {
        Dictionary<int, int> dic = new();

        PriorityQueue<int, int> priorityQueue = new();


        for (var i = 0; i < nums.Length; i++)
        {
            if (dic.ContainsKey(nums[i]))
            {
                dic[nums[i]]--;
            }
            else { dic[nums[i]] = 0; }
        }

        foreach (var elem in dic)
        {
            priorityQueue.Enqueue(elem.Key, elem.Value);
        }

        int[] arr = new int[k];

        for (var i = 0; i < k; i++)
        {
            arr[i] = priorityQueue.Dequeue();
        }
        
        return arr;
    }
}