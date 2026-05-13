#include<stdio.h>//1 2 4 8 16......nth
#include<math.h>
int main()
{
    int n;
    printf("Enter a num=");
    scanf("%d", &n);
    // for(int i=1; i<=pow(2,(n-1)); i=i*2)
    // {
    //     printf("%d ",i);
    // }
    for(int a=1, i=1; i<=n; i++){
        printf("%d ", a);
        a=a*2;
    }
}