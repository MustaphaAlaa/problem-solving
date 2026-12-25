/*
LeetCode 125  Valid Palindrome
*/

function isEnglishLetter(char: string): boolean {
    if (char === undefined) return false;
    return char.length === 1 && /^[a-zA-Z0-9]$/.test(char);
}

function isPalindrome(s: string): boolean {

    let left = 0, right = s.length - 1;
    while (left < right) {
        while (left < right && !isEnglishLetter(s[left])) {
            left++;
        }
        while (left < right && !isEnglishLetter(s[right])) {
            right--;
        }

        if (s[left].toLocaleLowerCase() != s[right].toLocaleLowerCase())
            return false;
        left++; right--;
    }
    return true;
};

let st = ".,"
let is = isPalindrome(st);
console.log(is);
// console.log("------------")
// st = "race a car"
// is = isPalindrome(st);
// console.log(is);

