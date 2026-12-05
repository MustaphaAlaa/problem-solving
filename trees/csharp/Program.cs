var probObj = new SubtreeOfAnotherTree();

// 1st tree: [3, 4, 5, 1, 2, null, null, null, null, 0]
//        3
//       / \
//      4   5
//     / \
//    1   2
//       /
//      0
var tree1 = new SubtreeOfAnotherTree.TreeNode(
    3,
    left: new SubtreeOfAnotherTree.TreeNode(
        4,
        left: new SubtreeOfAnotherTree.TreeNode(1),
        right: new SubtreeOfAnotherTree.TreeNode(2, left: new SubtreeOfAnotherTree.TreeNode(0))
    ),
    right: new SubtreeOfAnotherTree.TreeNode(5)
);

// 2nd tree: [4, 1, 2]
//      4
//     / \
//    1   2
var tree2 = new SubtreeOfAnotherTree.TreeNode(
    4,
    left: new SubtreeOfAnotherTree.TreeNode(1),
    right: new SubtreeOfAnotherTree.TreeNode(2)
);

System.Console.WriteLine($"2nd case {probObj.IsSubtree(tree1, tree2)}");

var probOjb2 = new SubtreeOfAnotherTree();

// 1st tree: [3, 4, 5, 1, 2]
//        3
//       / \
//      4   5
//     / \
//    1   2
var tree3 = new SubtreeOfAnotherTree.TreeNode(
    3,
    left: new SubtreeOfAnotherTree.TreeNode(
        4,
        left: new SubtreeOfAnotherTree.TreeNode(1),
        right: new SubtreeOfAnotherTree.TreeNode(2)
    ),
    right: new SubtreeOfAnotherTree.TreeNode(5)
);

// 2nd tree: [4, 1, 2]
//      4
//     / \
//    1   2
var tree4 = new SubtreeOfAnotherTree.TreeNode(
    4,
    left: new SubtreeOfAnotherTree.TreeNode(1),
    right: new SubtreeOfAnotherTree.TreeNode(2)
);

System.Console.WriteLine($"1st test case {probOjb2.IsSubtree(tree3, tree4)}");
