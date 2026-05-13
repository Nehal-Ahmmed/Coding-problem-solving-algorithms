#include <bits/stdc++.h>
using namespace std;

void display(int arr[], int n)
{
    for (int i = 0; i < n; i++)
    {
        cout << arr[i] << " ";
    }
    cout << endl;
}


void insertionSort(int arr[], int n)
{

    for(int i=1; i<n; i++){
        int key = arr[i];
        int j= i-1;

        while(j>= 0 && arr[j] >key){
            arr[j+1] = arr[j];
            j--;
        }
        arr[j+1] = key;
    }
}

int main()
{
    int arr[] = {12, 11, 13, 50, 6};
    int n = sizeof(arr) / sizeof(arr[0]);
    printf("Original array: \n");
    display(arr, n);
    insertionSort(arr, n);
    printf("Sorted array: \n");
    display(arr, n);
}
