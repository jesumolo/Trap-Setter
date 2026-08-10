using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class Deque<T>
{
    public T[] buffer;
    public int head;
    public int tail;
    public int count;

    public Deque(int cap = 8)
    {
        buffer = new T[cap];
        head = 0;
        tail = 0;
        count = 0;

    }

    public int Count()
    {
        return count;
    }

    public T PeekFront()
    {
        if (count <= 0)
        {
            throw new InvalidOperationException();
        }

        return buffer[head];
    }

    public T PeekBack()
    {
        if (count <= 0)
        {
            throw new InvalidOperationException();
        }

        int lastIndex = (tail - 1 + buffer.Length) % buffer.Length; //Getting the remainder here makes the tail wrap around if it reached the end of the array.

        return buffer[lastIndex];
    }

    public void Enqueue(T item) //PushBack
    {
        if (count == buffer.Length)
        {
            Resize();
        }

        buffer[tail] = item;
        tail = (tail + 1) % buffer.Length;  //Getting the remainder here makes the tail wrap around if it reached the end of the array.
        count++;    //Increase count of deque
    }

    public T PopFront()
    {
        if (count <= 0)
        {
            throw new InvalidOperationException();
        }

        T item = buffer[head];
        head = (head + 1) % buffer.Length;
        count--;

        return item;
    }

    public T PopBack()
    {
        if (count <= 0)
        {
            throw new InvalidOperationException();
        }

        tail = (tail - 1 + buffer.Length) % buffer.Length;
        T item = buffer[tail];
        count--;

        return item;
    }

    public void Clear()
    {
        //Doesn't need to erase the old values, as all functions in the class check count before adding or checking values,
        //and count is being set to 0 in the clear function. This means the old values will be overwritten.
        head = 0;
        tail = 0;
        count = 0;
    }

    private void Resize()
    {
        T[] newBuffer = new T[buffer.Length * 2];   //Create new array with double the size

        for (int i = 0; i < newBuffer.Length; i++)  //Copy elements from old array into the new one in the correct order
        {
            newBuffer[i] = buffer[(head + i) % count];
        }

        //Set new values for the resized array
        buffer = newBuffer;
        head = 0;
        tail = count;
    }
}
