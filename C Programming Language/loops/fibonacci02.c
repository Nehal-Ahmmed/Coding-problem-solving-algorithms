#include <stdio.h>
int main()
{
    int n, s=0;
    int a=1, b=1;
    printf("enter a number=");
    scanf("%d",&n);
    for (int i=1; i<=n; i++){
    printf(" %d",a);
    s=a+b;
    a=b;
    b=s;
    }

}