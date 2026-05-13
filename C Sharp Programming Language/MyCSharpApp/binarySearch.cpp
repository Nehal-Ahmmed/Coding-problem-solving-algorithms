#include<bits/stdc++.h>
using namespace std;

int main(){
    int t=7; 
    int n=4;
    int arr[]={2,5,7,1};
    int left=0,right=n-1;
    bool flag=false;

    for(int i=0; i<n; i++){
        cout<< arr[i]<<" ";
     }

    while(left<=right){
        int mid= (left+right)/2;

        if(arr[mid]==t){
            flag=true;
            break;
        }
        else if(arr[mid]<t){
            left = mid+1;
        }else{
            right= mid-1;
        }
    }

    if(flag)
        cout<<"found"<<endl;
    else
        cout<<"not found"<<endl;
}