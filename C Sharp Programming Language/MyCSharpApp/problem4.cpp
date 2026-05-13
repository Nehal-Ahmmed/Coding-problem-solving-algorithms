#include<iostream>
#include<bits/stdc++.h>
using namespace std;

int main(){
    int n;
    int target;
    cout<<"target: "<<endl;
    cin>>target;
    cout<<"length of array: "<<endl;
    cin>>n;
    cout<<"elements of array: "<<endl;
    int arr[n];
    for(int i=0; i<n; i++){
        cin>>arr[i];
    }
    int temp,flag=0,idx1,idx2;

    for(int i=0; i<n; i++){
        for(int j=i+1; j<n; j++){
            temp=arr[i]+arr[j];
            if(temp==target){
                flag=1;
                idx1=i;
                idx2=j;
            }
        }
    }

    if(flag){
        cout<<"Yes"<<idx1<<" and "<<idx2;
    }else{
        cout<<"not found";
    }

}