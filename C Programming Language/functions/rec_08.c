#include<stdio.h>//stair path count.you can take single or double steps.

int stair(int n){
    if(n==1) return 1;
    if(n==2) return 2;
    return stair(n-1)+stair(n-2);
}

int main(){
    int n;
    printf("Enter a number=");
    scanf("%d",&n);
    printf("%d ",stair(n));
    return 0; 
}