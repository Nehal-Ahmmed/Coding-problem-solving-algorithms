#include<stdio.h>//stair path count.you can take single or double steps or triple steps.

int stair(int n){
    if(n==1 || n==2) return n;
    if(n==3) return 4;
    return stair(n-1)+stair(n-2)+stair(n-3);
}



int main(){
    int n;
    printf("Enter a num=");
    scanf("%d",&n);
    int x=stair(n);
    printf("%d",x);
    return 0;
}