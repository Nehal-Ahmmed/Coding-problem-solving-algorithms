#include<stdio.h>
#include<string.h>

struct result{
    int sum;
    float avg;
};

struct Employee{
    int EmpNo;
    int salary;
    char name[100];
    char email[50];
};

struct result calculate(){
    int a=2;
    int b= 5;

    struct result r1;
    r1.sum=a+b;
    r1.avg= (float)(a+b)/2;

    return r1;
}




int main(){
//   struct result r1;
//   r1=calculate();
//   printf("sum- %d avg- %.2f",r1.sum,r1.avg);

struct Employee e[5];

for(int i=0; i<1; i++){
    scanf("%d %d",&e[i].EmpNo,&e[i].salary);
    getchar();
    gets(e[i].name);
    getchar();
    gets(e[i].email);
}

for (int i = 0; i < 1; i++)
{
    /* code */
    if (e[i].salary>20000)
    {
        /* code */
       printf("%d %d\n",e[i].EmpNo,e[i].salary);
        puts(e[i].name);
        puts(e[i].email);
    }
    
}


}