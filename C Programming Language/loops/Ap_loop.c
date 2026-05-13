#include<stdio.h>//100 97 94 91 88 85 82 79 76 73 70 67 64......nth
int main()
{
    int n;
    scanf("%d", &n);
    for(int a=100, i=1; i<=n && a>0; i++)
{
    printf("%d ",a);
    a=a-3;

}
return 0;
}