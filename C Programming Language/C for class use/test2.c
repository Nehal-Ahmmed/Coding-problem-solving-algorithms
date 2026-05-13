#include<stdio.h>

struct cal{
    float r;
    float a,b;
};

float areaofcircle(float r){
    float a=3.1416*r*r;
    return a;
}

float areaofrec(float a,float b){
    return a*b;
}


int main(){

    
    int n;
    printf("which option do you want: \n 1.area of circle \n 2.area of rectangle \n 3. statistics\n");
    scanf("%d",&n);

    int num=2;
    struct cal p[2];
    p[0].r=5;
    p[0].a=1;
    p[0].b=2;
    p[1].r=3;
    p[1].a=1;
    p[1].b=1;


    


    
    int j=0;
    float s2=0;
while (j<num)
{
    s2=s2+areaofrec(p[j].a,p[j].b);
}

int i=0;
int s1=0;
while (i<num)
{
    s1=s1+areaofcircle(p[i].r);
}    
    

    if(n==1){
        printf("total area of circle is %f",s1);
    }

    if(n==2){
      
        printf("total area of circle is %f",s2);
    }


    if(n=3){
        int s3=(s1/(s1+s2))*100;
        printf("%d",s3);
        printf("%d",100-s3);
    }
    
    
    
}