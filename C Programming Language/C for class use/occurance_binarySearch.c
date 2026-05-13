#include<stdio.h>

int firstOccurance(int arr[],int n,int key){
    int mid,result=-1;
    int left=0,right=n-1;
    while(left<=right){
        mid=(left+right)/2;

        if(arr[mid]==key){
            result=mid;
            right=mid-1;
        }
        else if(arr[mid]<key){
            left=mid+1;
        } else right=mid-1;
    }
    return result;
}


int lastOccurance(int arr[],int n,int key){
    int mid,result=-1;
    int left=0,right=n-1;
    while(left<=right){
        mid=(left+right)/2;

        if(arr[mid]==key){
            result=mid;
            left=mid+1;
        }
        else if(arr[mid]<key){
            left=mid+1;
        } else right=mid-1;
    }
    return result;
}


int occurance(int arr[],int n,int key){
    int first=firstOccurance(arr,n,key);
    int last=lastOccurance(arr,n,key);

    if(first==-1) return 0;
    return (last-first+1);

}





int main(){
    int arr[9]={-4,1,2,3,3,4,4,4,5};

    printf("%d",occurance(arr,9,4));

}
