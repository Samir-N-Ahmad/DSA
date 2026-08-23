class Node<T>(T key, Node<T>? left, Node<T>? right ){

    public T? Key {init; get;} = key;

    public Node<T>? Left {get;init;} = left;
    Node<T>? Right {get;init;} = right;


}