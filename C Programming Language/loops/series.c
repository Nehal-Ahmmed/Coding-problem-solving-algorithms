#include<stdio.h>//1-2+3-4+5-6.....n=??
int main()
{
    int n,s=0;
    printf("enter a number=");
    scanf("%d",&n);
    for(int i=1; i<=n; i++){
        if(i%2==0) s=s-i;
        else s=s+i;
    }
    printf("the sum is =%d ",s);
    return 0;
}