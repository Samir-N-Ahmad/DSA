#:include TreeNode.cs
using BTree;
TreeNode tree1 = new TreeNode(
    15,
    new TreeNode(
        8,
        new TreeNode(
            4,
            new TreeNode(2),
            new TreeNode(6)
        ),
        new TreeNode(
            12,
            new TreeNode(10),
            new TreeNode(14)
        )
    ),
    new TreeNode(
        25,
        new TreeNode(
            20,
            new TreeNode(18),
            null
        ),
        new TreeNode(
            30,
            null,
            new TreeNode(35)
        )
    )
);

TreeNode DeleteNode(TreeNode root, int key){

    if(root == null) return null;

    var n = _findNode(root);

    if(n != null)


    TreeNode _findNode(TreeNode? node, TreeNode parent){
        if(node == null) return null;
        if(key > node.val)
         return   _findNode(node.right, node);
        if(key < node.val )
         return  _findNode(node.left, node);
        else{
            // find the most left leaf in the right subtree
            TreeNode rightReplacment;
            // if has no children just delete
            if(node.right == null && node.left == null){
                if(parent.right.val == key)
                    parent.right = null;
                else
                    parent.left = null;
            }
            else if(node.left == null ){
                node.val = node.right.val;
                node.right = null;
            }
            else if(node.right == null ){
                node.val = node.left.val;
                node.left = null;
            }
            else{
                TreeNode? current = node.right;
                while(1){
                    if(current.left == null){
                        node.val = current.val;
                        
                    }
                    current = current.left;
                }   
            }
            return node;
        }

    }

    TreeNode Delete(TreeNode )
}


    


 

DeleteNode(tree1, 20);
DeleteNode(tree1, 30);