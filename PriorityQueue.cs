using System;


Heap<int> heap = new ([2,1,0,4,3,5,6]);




public class Heap<T>{
    
    private List<T> _data = new ();

    // Heapify
    public Heap(List<T> list){
        _data = list;

        Console.WriteLine($"Heap is initialized");
        Console.WriteLine($"parent of the third item is {_getParent(6)}");
        Console.WriteLine($"Left of the third item is {_getLeft(2)}");
        Console.WriteLine($"Right child of the third item is {_getRight(2)}");
    }

    public void Insert(T item){

    }

    public T Pop(){

        throw new NotImplementedException();
    }

    public T Peek(){
        throw new NotImplementedException();
    }

    private bool _isMinHeap(){


        throw new NotImplementedException(); 
    }

    private bool _isMaxHeap(){

        throw new NotImplementedException(); 
    }

    private T? _getParent(int index){
        if(Count < index) throw new Exception("Index is out of bounds");
        int parentIndex = (index -1) /2;

        if(parentIndex < 0  ) throw new Exception("Parent does not exist");

     
        return _data[parentIndex];
    }

    private T? _getLeft(int index){
        if(Count < index) throw new Exception("Index is out of bounds");
        int childIndex = index *2 +1;

        if(childIndex > Count) throw new Exception("child does not exist");

        return _data[childIndex];
 
    }

    private T? _getRight(int index){
        if(Count < index) throw new Exception("Index is out of bounds");
        int childIndex = index *2 + 2;

        if(childIndex > Count) throw new Exception("child does not exist");

        return _data[childIndex];
 
    }
    public int Count => _data.Count();
}