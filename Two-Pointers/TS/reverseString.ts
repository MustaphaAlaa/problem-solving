// LeetCode 344. Reverse String



/**
 Do not return anything, modify s in-place instead.
 */
function reverseString(s: string[]): void {
    let left = 0, right = s.length - 1;
    for (; left < right; left++, right--) {
        let temp = s[left];
        s[left] = s[right];
        s[right] = temp;
    }
};



