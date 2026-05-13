#include<stdio.h>
void main(){
 int n=6;

int arr[]={1,5,6,8,2,3};

int max=arr[0],min=arr[0];
for(int i=0; i<n; i++){
    scanf("%d",&arr[i]);

    if(i){
        if(arr[i]>max) max=arr[i];
        if(arr[i]<min) min=arr[i];
    }
    else{
        max=arr[i];
        min=arr[i];
    }
}
printf("Max val-%d Min val-%d",max,min);
}