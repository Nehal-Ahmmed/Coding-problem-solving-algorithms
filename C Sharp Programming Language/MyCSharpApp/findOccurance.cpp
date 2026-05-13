#include<bits/stdc++.h>
using namespace std;

int main(){
    int t=7; 
    int n=4;
    int mid;
    int occurance=0;
    int fIndex,lIndex;
    int arr[]={2,5,7,7};
    int left=0,right=n-1;
    bool flag=false;

    for(int i=0; i<n; i++){
        cout<< arr[i]<<" ";
     }

    while(left<=right){
        mid= (left+right)/2;

        if(arr[mid]==t){
            flag=true;
            fIndex=mid;
            occurance=1;
            break;
        }
        else if(arr[mid]<t){
            left = mid+1;
        }else{
            right= mid-1;
        }
    }

    // if(flag){
    //     left=fIndex+1;
    //     while(left<=right){
    //     int mid= (left+right)/2;

    //     if(arr[mid]==t){
    //         flag=true;
    //         fIndex=mid;
    //         break;
    //     }
    //     else if(arr[mid]<t){
    //         left = mid+1;
    //     }else{
    //         right= mid-1;
    //     }
    // }
    // }

    //     int p=lIndex+1;
    //     while (arr[p]==t)
    //     {
    //         occurance++;
    //         p++;
    //     }

    // cout<<endl;
    // cout<<occurance<<endl;
        
}