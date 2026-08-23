

Node<int> rightNode = new (4,null, null );
Node<int> left2 = new (5, null, null);
Node<int> leftNode = new (3, left2, null);
Node<int> tree = new (2, leftNode,rightNode );
Console.WriteLine(tree.Left.Left.Key);

class Node<T>(T key, Node<T>? left, Node<T>? right ){

    public T? Key {init; get;} = key;

    public Node<T>? Left {get;init;} = left;
    Node<T>? Right {get;init;} = right;


}