#:include TreeNode.cs

using BTree;

int diameter = 0;

var node1 = new TreeNode(
            1,
            right: new TreeNode(
                2,
                right: new TreeNode(
                    3,
                    right: new TreeNode(
                        4,
                        right: new TreeNode(5)
                    )
                )
            )
        );



  var node2 =      new TreeNode(
            1,

            left: new TreeNode(
                2,
                left: new TreeNode(
                    4,
                    left: new TreeNode(6)
                )
            ),

            right: new TreeNode(
                3,
                right: new TreeNode(
                    5,
                    right: new TreeNode(7)
                )
            )
        );

        var node3 = new TreeNode(1, 
            new TreeNode(2
              
            ));

 var node4 = new TreeNode(1, 
            new TreeNode(2,
                new TreeNode(4),
                new TreeNode(5)
            ),
            new TreeNode(3));
        // Console.WriteLine($"{GetDiameter(node1)}");
        // Console.WriteLine($"{GetDiameter(node2)}");
        Console.WriteLine($"{GetMaxPath(node3)} and diameter {GetDiameter(node3)}");
int GetMaxPath(TreeNode? node){

    if(node == null) return 0;

    int left = GetMaxPath(node.left) + 1;
    int right = GetMaxPath(node.right)+ 1;

    // diameter = Math.Max(left+right, diameter);
    return Math.Max(left, right);

}


int GetDiameter(TreeNode? node){
    if(node == null) return 0;

   int currentDiameter = GetMaxPath(node.left)+GetMaxPath(node.right);
    diameter = Math.Max(currentDiameter, diameter);
   GetDiameter(node.left); 
   GetDiameter(node.right);

   return diameter;

}

