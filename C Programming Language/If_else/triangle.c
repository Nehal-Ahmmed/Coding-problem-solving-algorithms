#include<stdio.h>
int main()
{
    int a,b,c;
    printf("sides=");
    scanf("%d %d %d",&a, &b, &c);
    if( (a+b)>c && (b+c)>a && (a+c)>b){
        printf("triangle possible");
    }
    else printf("not  possible");
    return 0;
}