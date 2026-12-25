#include <cstdlib>
#include <iostream>
#include <vector>
using namespace std;

bool ContainsNearbyDuplicate(vector<int> &nums, int k)
{
    unordered_map<int, int> dic;

    for (int i = 0; i < (int)nums.size(); i++)
    {
        if (dic.find(nums[i]) != dic.end())
        {
            if (abs(dic[nums[i]] - i) <= k)
                return true;
            else
                dic[nums[i]] = i;
        }
        else
            dic[nums[i]] = i;
    }
    return false;
}

int main()
{
    vector<int> vec = {1, 2, 3, 1};
    bool i = ContainsNearbyDuplicate(vec, 3);
    cout << "{1, 2, 3, 1}, 3 res -> "  << i << "\n";

    vec = {1, 2, 3, 1, 2, 3};
    i = ContainsNearbyDuplicate(vec, 2);
    cout << "{1, 2, 3, 1, 2, 3}, 2 res -> " << i << "\n";
}