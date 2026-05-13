
#include<stdio.h>

void sort(int arr[], int l, int r, int m){
    int n1=m-l+1;
    int n2=r-m;

    int part1[n1];
    int part2[n2];

    for(int i=0; i<n1; i++){
        part1[i]=arr[l+i];
    }
    for(int i=0; i<n2; i++){
        part2[i]=arr[m+1+j];
    }

    int k=l;
    int j=0,i=0;
    while(i<n1 && j<n2){
        
    }
}

void recursivecall(int arr[], int l, int r){
if(l<r){

    int m=(l+r)/2;
    recursivecall(arr,l,m);
    recursivecall(arr,m+1,r);

    sort(arr, l, r, m);
}
}


int main(){
    int arr[]={5,6,1,2,3,4};
}