#include<stdio.h>
#include<stdbool.h>
#include<math.h>
#include<string.h>
#include<stdlib.h>
#include<ctype.h>
#include<limits.h>
//for prime 
bool isprime(int n){
    if(n<=1) return false;
    if(n<=3) return true;
    for(int i=2; i<n; i++){
        if(n%i==0) return false;
    }
    return true;
}

//for superprime
bool isSuperprime(int n){
    while (n>0)
    {
       if (!isprime(n))
       {
        return false;
       }
       
       n=n/10;
    }
    return true;
    
}

//for triangle

//     0
//    010
//   01110
//  0111110
// 011111110
void triangle(){
    int N;
    scanf("%d",&N);
    int nsp=N-1;
    int num=1;

    for(int i=1; i<=N; i++){

        for(int k=1; k<=nsp; k++ ){
            printf(" ");
        }

        for(int j=1; j<=num; j++){
            if(j==1 || j==2*i-1){
                printf("0");
            } else printf("1");
        }
        printf("\n");
        num+=2;
        nsp--;
    }
}

//for matrix of unique number
void matrix(){
    int N,M;
    scanf("%d%d",&N,&M);
    int arr[N][M];

    for(int i=0; i<N; i++){
        for(int j=0; j<M; j++){
            scanf("%d",&arr[i][j]);
        }
    }

      for(int i=0; i<N; i++){
        bool isunique;
        for(int j=0; j<M; j++){
            int temp=arr[i][j];


            for(int k=0; k<M; k++){
               isunique=true;
                if(arr[i][k]==arr[i][j]){
                    isunique=false;
                }
            }

            if(isunique==true)
           printf("%d ",arr[i][j]);
           else printf("");
        } 
        printf("\n");
    }
}

//binary search
int binarySearch() {
    int n=5;
    int arr[]={1,2,3,4,5};
    int key=4;
    int low = 0;
    int high = n - 1;

    while (low <= high) {
        int mid = low + (high - low) / 2; // Calculate mid to avoid potential overflow

        if (arr[mid] == key) {
            return mid; // Key found at index mid
        } else if (arr[mid] < key) {
            low = mid + 1; // Key is in the right half
        } else {
            high = mid - 1; // Key is in the left half
        }
    }

    return -1; // Key not found
}

//converting to decimal to binary using recurssion

void binary(int n){
    if(n==0) return;
    binary(n/2);
    printf("%d",n%2);
    return;
}

void octal(int n){
    if(n==0) return;
    octal(n/8);
    printf("%d",n%8);
    return;
}

int floatingNumber() {
  float y = 98.7654;

  printf("%7.4f\n", y);    // Output:  98.7654
  printf("%f\n", y);        // Output: 98.765401
  printf("%7.2f\n", y);    // Output:  98.77
  printf("%-7.2f\n", y);    // Output: 98.77   (Left-aligned)
  printf("%07.2f\n", y);    // Output: 098.77 (Zero-padded)
  printf("%*.*f\n", 7, 2, y); // Output:  98.77 (Width and precision from arguments)

  printf("\n"); // Newline for spacing

  printf("%10.2e\n", y);    // Output: 9.88e+001 (Scientific notation)
  printf("%11.4e\n", -y);   // Output: -9.8765e+001 (Scientific notation, negative)
  printf("%-10.2e\n", y);   // Output: 9.88e+001 (Left-aligned scientific notation)
  printf("%e\n", y);        // Output: 9.876540e+001 (Default scientific notation)

  return 0;
}

//bubble sorting
int bubbleSorting(){
int n;
printf("n=");
scanf("%d",&n);

//int arr[7]={1,4,13,5,9,7,4,6};
int arr[n];
for(int i=0; i<n; i++){
    scanf("%d",&arr[i]);
}

for(int i=0; i<n-1; i++){
    for(int j=0; j<n; j++){
        if(arr[j]>arr[j+1]){

            int temp=arr[j];
            arr[j]=arr[j+1];
            arr[j+1]=temp;
        }
    }
}
for(int k=0; k<n; k++){
    printf("%d ",arr[k]);
}
}

//second large
void slarge(){

     int rows, cols;

    printf("Enter the number of rows: ");
    scanf("%d", &rows);
    printf("Enter the number of columns: ");
    scanf("%d", &cols);

    int arr[rows][cols];

     printf("Enter the elements of the 2D array:\n");
    for (int i = 0; i < rows; i++) {
        for (int j = 0; j < cols; j++) {
            scanf("%d", &arr[i][j]);
        }
    }

    int l=arr[0][0];
    int sl=arr[0][0];
    for(int i=0; i<rows; i++){
        for(int j=0; j<cols; j++){
            if(arr[i][j]>l){
                sl=l;
                l=arr[i][j];
            }
        }
    }

     printf("The second largest element is: %d\n", sl);
}

//average
void avg(){
    int n,sum=0;
    float avg;
    scanf("%d",&n);
    int arr[n];

    for (int i = 0; i < n; i++)
    {
        /* code */
        scanf("%d",&arr[i]);
        sum+=arr[i];
    }
    avg=sum/n;
    printf("%f",avg);
    
}

//reversing 
void number(){
    int n, d;

    printf("Enter an integer number n: ");
    scanf("%d", &n);

    printf("Enter a digit d: ");
    scanf("%d", &d);

    int temp = n;
    int result = 0;
    int power = 0;

    while (temp > 0) {
        int lastDigit = temp % 10;
        if (lastDigit == d) {
            result += 0 * pow(10, power); // Multiply 0 with power of 10
        } else {
            result += lastDigit * pow(10, power);
        }
        temp /= 10;
        power++;
    }

    printf("Result: %d\n", result);

}

int factorial(int n){
   if(n==0) return 1;
   else return n*factorial(n-1);
}

int fib(int n){
if(n<=1) return n;
    return fib(n-1)+fib(n-2);
}


void pascal(){
    int n=5; 
    int nsp=n-1;
    int coef=1;

    for(int i=0; i<n; i++){
        for(int j=1; j<=nsp; j++){
            printf(" ");
        } nsp--;

        for(int j=0; j<=i; j++){

            if(j==0){
                coef=1;
            } else
            coef=coef*(i-j+1)/j;

            printf("%2d",coef);
        }

        printf("\n");
    }
}

//using recurssion : x to the power n
int fn(int x,int n){
if(n==0) return 1;
return x*fn(x,n-1);
}

//pointer
void pointer(){
    int i = 10;
int *p, **q;
p = &i;
q = &p;
printf("%d\n", &q);
printf("%d\n", q);
printf("%d\n", *p);
printf("%d", **q);

}

void evenodd(){
    int n=4;

    if((n&1)==0)
        printf("even");
    else printf("odd");
}

void smallest(){
    int a=1,b=2,c=3;
    int small=(a<b)?(a<c)?a:c : (b<c)?b:c;
    printf("%d",small);
}

void fibo(){
    int a=0,b=1,c=0,n=7;
    printf("1 ");
    for(int i=1; i<n; i++){
        c=a+b;
        printf("%d ",c);
        a=b;
        b=c;
    }
}

void pattern(){
    int n=6;
    printf("0 ");
    for(int i=2;i<=n; i++){
        if(i%2==0) printf("%d ",i*i+1);
        else printf("%d ",i*i-1);
    }
}


void Goto(){
 int i=1;
 A:
 if(i<=100){
    printf("%d ",i);
    i++;
    goto A;
 } else 
 printf("\n");
 return;
}

void arrayPointer(){
    int arr[3]={1,2,3};
    int *ptr;
    ptr=arr;
    int i=0;
    while(i<3){
    printf("%d ",ptr);
    i++;
    ptr++;
    }
}

void pattern2(){
    int n=5;
    for(int i=1; i<=n; i++){
        int a=i;
        for(int j=1; j<=n; j++){
            if(a<=n) printf("%d ",a);
            else printf("%d ",a-n);

            a++;
        }
        printf("\n");
    }
}

//use of frequency array
void freq(){
    int n=5;
    int arr[]={1,2,2,6,7};
    int max=arr[0];
    for(int i=0; i<n; i++){
        if(arr[i]>max) max=arr[i];
    }

   

    int f[]={0};
    int max_idx=0;

    for(int i=0; i<n; i++){
        f[arr[i]]+=1;
    }

    for(int i=0; i<max; i++){
        printf("%d ",f[i]);
        if(f[max_idx]<f[i]) max_idx=i;
    }

    printf("%d",max_idx);

}

//swaping
void swap(){
    int x=1,y=2,z=3;

    int temp=x;
    x=y;
    y=z;
    z=temp;

    printf("%d %d %d",x,y,z);
}

void secondlargest(){
    int arr[2][2]={1,1,2,5};
    int m=arr[0][0];
    int sm=arr[0][0];

    for(int i=0; i<2; i++){
        for(int j=0; j<2; j++){
            if(arr[i][j]>m){
                sm=m;
                m=arr[i][j];
            }
        }
    }
    printf("%d",sm);
}


//taking input of an string with space
void str(){
    char str[100];
    printf("Enter your full name : ");
    scanf("%[^\n]s",str);
    printf("%s",str);
}

//armstrong number:
void isArmstrong(int num) {
    int sum=0,digit=0,temp=num,rem=0;

    while(temp>0){
        temp/=10;
        digit++;
    }

    temp=num;
    while(temp>0){
        rem=num%10;
        num=num/10;
        sum+=pow(rem,digit);
    }
    if(num==sum){
        printf("armstrong");
    } else printf("not armstrong");
    
}

//delete array element
void deleteArrayElement(){
    int arr[]={1,6,5,2,4,7,8,6};

    int n=5;

    for(int i=n; i<8-1; i++){
        arr[n]=arr[n+1];
    }

    for(int i=0; i<7; i++){
        printf("%d ",arr[i]);
    }


}

//calloc
void Calloc(){
    float *arr;

     // Allocate memory for 5 floats, and initialize all to 0.0
     arr=(float *)calloc(5,sizeof(float));

     for (int i = 0; i < 5; i++) {
        printf("%f ", arr[i]); // Output: 0.000000 five times
    }

}

//malloc
void Malloc(){
    int *arr;
    arr=(int *)malloc(5*sizeof(int));
    
    for(int i=0; i<5; i++){
        printf("%d ", arr[i]);
    }

}

void dancing(){
    char str[]="This is dance";
    int p=0,i=0;
    printf("%s",str);

    while(str[i]!='\0'){
        if(p%2==0){
            str[i]=toupper(str[i]);
        } else  str[i]=tolower(str[i]);
        if(str[i]!=' '){
            p++;
        }
    }
    printf("%s",str);
}

void binaryToDecimal(){
    int n;
    printf("Enter a binary digit: ");
    scanf("%d",&n);


    int sum=0;
    int i=0;
    while(n>0){
        int temp=n%10;
        n/=10;
        if(temp==1){
            sum+=pow(2,i);
        } 
        i++;
    }
    printf("%d",sum);
}

int sum_arrayElement(float c[],float n){
float sum=0;
    for(int i=0; i<n; i++){
        sum+=c[i];
    }
    return sum;
}

void cgpa(){
    int n;
    printf("enter the number of sumjects: ");
    scanf("%d",&n);

float c[]={3,3,3,3,2,1.5,1.5,1.5,.75};
float G[n];

for(int i=0; i<n; i++){
    scanf("%f",&G[i]);
}

float total_credit=sum_arrayElement(c,n);

float total_cg=0;

for(int i=0; i<n; i++){
    total_cg+=c[i]*G[i];
}

float avg_cg=total_cg/total_credit;

printf("%.2f",avg_cg);
}


int main(){
  
 //triangle();
 //matrix();
// 
// binary(10);
// octal(50)
// floatingNumber();
// bubbleSorting();
// slarge();
//avg();

//number();

// int n=fib(6);
// printf("%d",n);
// pascal();
// printf("%d",fn(2,5));
// pointer();
//evenodd();
//smallest();

//fibo();
//pattern();
//Goto();
//arrayPointer();
//pattern2();
// freq();
//swap();

// secondlargest();
// str();
//isArmstrong(153);

// deleteArrayElement();

//Calloc();
//Malloc();
//dancing();
// binaryToDecimal();

// cgpa();
int brr[]={1,2,3};
int s=sizeof(brr)/sizeof(brr[0]);
printf("%d",s);
}