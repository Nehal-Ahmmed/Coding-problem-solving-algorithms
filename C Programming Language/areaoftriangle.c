#include<stdio.h>
#include<math.h>
main()
{
    float a, A;
    printf("side=");
    scanf("%f",&a);
    A= (sqrt(3)/4)*pow(a,2);
    printf("the area is= %f",A);
    return 0;
}